using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DataModel.Entities
{
    public class GeneralSetting
    {
        [Key]
        public long GeneralSettingId { get; set; }

        [StringLength(10)]
        public string? LcRate { get; set; }
    }
}
