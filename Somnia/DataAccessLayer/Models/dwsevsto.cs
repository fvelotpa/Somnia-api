using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Campi da vedere e quali non , in  tipo analisi (DWH)
/// </summary>
[PrimaryKey("dsv_coddimd", "dsv_coddwim", "dsv_dataora", "codditt")]
[Table("dwsevsto")]
public partial class dwsevsto
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// cod. tipo analisi
    /// </summary>
    [Key]
    public short dsv_coddwim { get; set; }

    /// <summary>
    /// n. progr. di campo (cioè della dim o del fact selezionato)
    /// </summary>
    [Key]
    public int dsv_coddimd { get; set; }

    /// <summary>
    /// Visualizza dimensione fact S/N quando di riapre quel tipo analisi
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string dsv_visdet { get; set; } = null!;

    /// <summary>
    /// data ora (comrpeso i secondi) della memorizzazione
    /// </summary>
    [Key]
    [Column(TypeName = "datetime")]
    public DateTime dsv_dataora { get; set; }
}
