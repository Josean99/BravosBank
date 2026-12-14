using MediatR;
using Microsoft.Extensions.Logging;
using MongoDB.Driver;
using Services.Onboarding.Command.Features.Abstractions;
using Shared.EventSourcing.Persistance.Repositories.Interfaces;

namespace Services.Onboarding.Command.Infrastructure.Behaviors
{
    public sealed class TransactionBehavior<TRequest, TResponse>(IUnitOfWork unitOfWork, ILogger<TransactionBehavior<TRequest, TResponse>> logger) : IPipelineBehavior<TRequest, TResponse>
        where TRequest : notnull
    {
        private const int MaxAttempts = 3;
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly ILogger<TransactionBehavior<TRequest, TResponse>> _logger = logger;

        public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
        {
            // Queries don't need a transaction, and a command sent from another command joins the existing one
            if (request is not ICommand<TResponse> || _unitOfWork.HasActiveTransaction)
            {
                return await next(cancellationToken);
            }

            for (var attempt = 1; ; attempt++)
            {
                await _unitOfWork.BeginAsync(cancellationToken);
                try
                {
                    var response = await next(cancellationToken);
                    await _unitOfWork.CommitAsync(cancellationToken);
                    return response;
                }
                // MongoDB guarantees the whole transaction was aborted, so the command can safely run again
                catch (MongoException ex) when (ex.HasErrorLabel("TransientTransactionError") && attempt < MaxAttempts)
                {
                    await _unitOfWork.RollbackAsync(CancellationToken.None);
                    _logger.LogWarning(ex, "Transient transaction error in {Request}. Retrying ({Attempt}/{MaxAttempts})", typeof(TRequest).Name, attempt, MaxAttempts);
                }
                catch
                {
                    await _unitOfWork.RollbackAsync(CancellationToken.None);
                    throw;
                }
            }
        }
    }
}
