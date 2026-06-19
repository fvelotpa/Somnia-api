using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "ug_tabella")]
[Table("ultaggtab")]
public partial class ultaggtab
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string ug_tabella { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime ug_ultagg { get; set; }
}
