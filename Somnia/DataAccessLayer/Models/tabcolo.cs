using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("tb_codcolo", "codditt")]
[Table("tabcolo")]
public partial class tabcolo
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    [StringLength(4)]
    [Unicode(false)]
    public string tb_codcolo { get; set; } = null!;

    [StringLength(20)]
    [Unicode(false)]
    public string? tb_descolo { get; set; }
}
