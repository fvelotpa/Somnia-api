using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Righecontratti quadro
/// </summary>
[PrimaryKey("cqm_progr", "cqm_riga", "codditt")]
[Table("coqmov")]
public partial class coqmov
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Id del contratto quadro
    /// </summary>
    [Key]
    public int cqm_progr { get; set; }

    /// <summary>
    /// Num. progressivo riga nello schema (=id del task nello schema)
    /// </summary>
    [Key]
    public int cqm_riga { get; set; }

    /// <summary>
    /// descrizione
    /// </summary>
    [StringLength(80)]
    [Unicode(false)]
    public string? cqm_descr { get; set; }

    /// <summary>
    /// tipo campo : T=testo, V=valore, N=numero, D=data
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string cqm_tipocamp { get; set; } = null!;

    /// <summary>
    /// valore testo o data
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? cqm_valtext { get; set; }

    /// <summary>
    /// valore numero
    /// </summary>
    [Column(TypeName = "money")]
    public decimal? cqm_valnum { get; set; }

    /// <summary>
    /// data ora creazione/modifica record
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime cqm_ultagg { get; set; }

    /// <summary>
    /// Nome utente creatore/modificatore del record
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? cqm_opnome { get; set; }

    /// <summary>
    /// note (memo)
    /// </summary>
    [Unicode(false)]
    public string? cqm_note1 { get; set; }

    /// <summary>
    /// note (stringa 255 car)
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? cqm_note2 { get; set; }

    [ForeignKey("cqm_progr, codditt")]
    [InverseProperty("coqmovs")]
    public virtual coqtest coqtest { get; set; } = null!;
}
