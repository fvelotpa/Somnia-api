using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Impostazione analisi, filtri (DWH)
/// </summary>
[PrimaryKey("fi_coddwim", "fi_progr", "fi_dataora", "codditt")]
[Table("dwfilsto")]
public partial class dwfilsto
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// cod. analisi
    /// </summary>
    [Key]
    public short fi_coddwim { get; set; }

    /// <summary>
    /// progressivo (dal counter del temporaneo, riscritto ogni volta)
    /// </summary>
    [Key]
    public int fi_progr { get; set; }

    /// <summary>
    /// id. della dimensione o del fact (vedi tabdimd)
    /// </summary>
    public int fi_coddimd { get; set; }

    /// <summary>
    /// condizione not
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string fi_not { get; set; } = null!;

    /// <summary>
    /// considera anche valori null
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string fi_null { get; set; } = null!;

    /// <summary>
    /// tipo condiz: U=uguale Z=diverso A=maggiore B=minore C=magg o ug D = min o ug L=like T=tra
    /// </summary>
    [StringLength(10)]
    [Unicode(false)]
    public string? fi_tipocond { get; set; }

    /// <summary>
    /// valore (o primo valore)
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? fi_val1 { get; set; }

    /// <summary>
    /// valore (o primo valore)
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? fi_val2 { get; set; }

    /// <summary>
    /// descr. decodificata del 1.o valore
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? fi_descrval1 { get; set; }

    /// <summary>
    /// alias del campo di tabdimd
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? fi_alias { get; set; }

    /// <summary>
    /// per i facts, filtro in where  (non usato per ora)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string fi_filwhere { get; set; } = null!;

    /// <summary>
    /// data ora (comrpeso i secondi) della memorizzazione
    /// </summary>
    [Key]
    [Column(TypeName = "datetime")]
    public DateTime fi_dataora { get; set; }

    /// <summary>
    /// S/N: se S è modificabile solo dall&apos;apposita formettina di impostazione filtri, diversmente anche direttamente in griglia
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string fi_readonly { get; set; } = null!;
}
