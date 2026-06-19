using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "codGruppo")]
[Table("ZRT_CRM_Gruppi_old")]
public partial class ZRT_CRM_Gruppi_old
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int codGruppo { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? DescGRuppo { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? note { get; set; }

    [StringLength(70)]
    [Unicode(false)]
    public string? EmailGruppo { get; set; }
}
