using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("tb_codmesg", "codditt")]
[Table("tabmesg")]
public partial class tabmesg
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public short tb_codmesg { get; set; }

    [StringLength(60)]
    [Unicode(false)]
    public string? tb_desmes1 { get; set; }

    [StringLength(60)]
    [Unicode(false)]
    public string? tb_desmes2 { get; set; }
}
