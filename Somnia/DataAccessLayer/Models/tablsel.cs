using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Elenco liste selezionate cl/forn.(valori raggrup.)
/// </summary>
[PrimaryKey("tb_codlsel", "codditt")]
[Table("tablsel")]
public partial class tablsel
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Cod. id. lista selezionata
    /// </summary>
    [Key]
    public short tb_codlsel { get; set; }

    /// <summary>
    /// descrizone della lista
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tb_deslsel { get; set; }

    /// <summary>
    /// Note
    /// </summary>
    [Unicode(false)]
    public string? tb_lselnote { get; set; }

    /// <summary>
    /// data compilazione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tb_dtcomp { get; set; }

    /// <summary>
    /// V=valori raggruppamenti L=lista selez.
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tipolv { get; set; } = null!;

    /// <summary>
    /// cod. raggrupp.( &lt;&gt;0 solo per tipi =V)
    /// </summary>
    public short tb_codragg { get; set; }

    /// <summary>
    /// tipo &apos;C=solo cli/forn L=lead ( non usato : E=emtrambi)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tipocl { get; set; } = null!;

    /// <summary>
    /// Cod. incaricato (gest. accessi CRM) (OBS)
    /// </summary>
    public int tb_opinc { get; set; }

    /// <summary>
    /// Nome operatore &apos; new crm : rel 15
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string tb_opnomeinc { get; set; } = null!;

    /// <summary>
    /// Nome PDF
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tb_nomepdf { get; set; }

    /// <summary>
    /// Query di sostituzioni/aggiornamento lista
    /// </summary>
    [Unicode(false)]
    public string? tb_query { get; set; }

    /// <summary>
    /// Data salvataggio query
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tb_dtaggquery { get; set; }
}
