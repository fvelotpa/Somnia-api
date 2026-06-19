using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "zlm_padre", "zlm_figlio", "zlm_padrefas", "zlm_figliofas", "codditt", "zlm_codstab")]
[Table("zzllcmake")]
[Index("zlm_padre", Name = "zzllcmake_key1")]
[Index("zlm_figlio", Name = "zzllcmake_key2")]
public partial class zzllcmake
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string zlm_padre { get; set; } = null!;

    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string zlm_figlio { get; set; } = null!;

    public short zlm_select { get; set; }

    [Key]
    public short zlm_padrefas { get; set; }

    [Key]
    public short zlm_figliofas { get; set; }

    /// <summary>
    /// Cod. stabilimento
    /// </summary>
    [Key]
    public short zlm_codstab { get; set; }
}
