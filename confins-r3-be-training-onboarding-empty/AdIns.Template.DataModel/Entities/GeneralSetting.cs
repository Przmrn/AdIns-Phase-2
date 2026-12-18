using AdIns.DataModel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DataModel.Entities
{
    [Table("GENERAL_SETTINGS")]
    public class GeneralSetting : BaseEntity
    {
        [Key]
        [Column("GENERAL_SETTING_ID")]
        public long GeneralSettingId { get; set; }

        [StringLength(10)]
        [Column("LC_RATE")]
        public string LcRate { get; set; }
    }
}
