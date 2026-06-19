using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// dati di una statistica salvata in storico (DWH)
/// </summary>
[Table("dwdatisto")]
[Index("dds_idrk", Name = "dwdatisto_keyqua")]
[Index("dds_dataora", Name = "dwdatisto_keysec")]
[Index("dds_coddwim", Name = "dwdatisto_keyter")]
public partial class dwdatisto
{
    /// <summary>
    /// progressivo contatore univoco
    /// </summary>
    [Key]
    public int dds_progr { get; set; }

    /// <summary>
    /// cod. tipo analisi (K)
    /// </summary>
    public short dds_coddwim { get; set; }

    /// <summary>
    /// data ora (comrpeso i secondi) della memorizzazione (K)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime dds_dataora { get; set; }

    /// <summary>
    /// n. progr. di record (id record del datatable) (K)
    /// </summary>
    [StringLength(12)]
    [Unicode(false)]
    public string dds_idrk { get; set; } = null!;

    /// <summary>
    /// nome colonna (K)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string dds_nomecol { get; set; } = null!;

    /// <summary>
    /// valore colonna
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? dds_valcol { get; set; }
}
