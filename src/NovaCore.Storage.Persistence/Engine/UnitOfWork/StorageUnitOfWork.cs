using NovaCore.BuildingBlock.Application.Abstractions.Persistence;
using NovaCore.BuildingBlock.Persistence.Ef.PostgreSql;

namespace NovaCore.Storage.Persistence.Engine.UnitOfWork;

public sealed class StorageUnitOfWork(StorageDbContext context)
    : PostgreSqlUnitOfWork<StorageDbContext>(context), IUnitOfWork
{
}
