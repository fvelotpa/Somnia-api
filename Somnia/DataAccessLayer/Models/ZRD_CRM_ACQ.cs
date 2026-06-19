using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("ID", "codditt", "codlead")]
[Table("ZRD_CRM_ACQ")]
public partial class ZRD_CRM_ACQ
{
    [Key]
    public int ID { get; set; }

    [Key]
    [StringLength(12)]
    public string codditt { get; set; } = null!;

    [Key]
    public int codlead { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Seriale { get; set; }

    [StringLength(100)]
    public string? Articolo { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? Data { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? COD_Garanzia { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? Conc_agente { get; set; }
}
