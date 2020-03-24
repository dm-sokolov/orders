using FluentNHibernate.Mapping;
using Orders.Core.Models;

namespace Orders.Core.Mappings
{
    public class StatusWorkflowMap : ClassMap<StatusWorkflow>
    {
        public StatusWorkflowMap()
        {
            Table("status_workflow");
            Id(i => i.Id, "id")
                .GeneratedBy.Native();
            References(i => i.StatusFrom, "status_from")
                .Cascade.None();
            References(i => i.StatusTo, "status_to")
                .Cascade.None();
        }
    }
}
