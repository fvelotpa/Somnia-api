using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "tb_codtema")]
[Table("tabtema")]
public partial class tabtema
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public short tb_codtema { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string tb_destema { get; set; } = null!;
}
