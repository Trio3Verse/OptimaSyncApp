namespace OptimaSyncApp.Core.Models;

public interface IReferenceDataEntity<TSelf>
    where TSelf : class, IReferenceDataEntity<TSelf>
{
    Guid Id { get; }
    void MergeWith(TSelf updatedEntity);
}
