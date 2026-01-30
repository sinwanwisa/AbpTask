using Riok.Mapperly.Abstractions;
using TaskManagement.WorkTasks;
using Volo.Abp.Mapperly;

namespace TaskManagement;

/*
 * You can add your own mappings here.
 * [Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
 * public partial class TaskManagementApplicationMappers : MapperBase<BookDto, CreateUpdateBookDto>
 * {
 *    public override partial CreateUpdateBookDto Map(BookDto source);
 *
 *    public override partial void Map(BookDto source, CreateUpdateBookDto destination);
 * }
// */

[Mapper]
public partial class TaskManagementApplicationMappers : MapperBase<WorkTask, WorkTaskDto>

{
    public override partial WorkTaskDto Map(WorkTask source);

    public override partial void Map(WorkTask source, WorkTaskDto destination);
}