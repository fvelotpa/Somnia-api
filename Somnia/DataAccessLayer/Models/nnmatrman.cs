using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// matricole : Manutenzione programmata per cliente
/// </summary>
[PrimaryKey("mp_codart", "mp_codtaco", "mp_conto", "mp_matric", "codditt")]
[Table("nnmatrman")]
public partial class nnmatrman
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// cod. sottogruppo merceologico
    /// </summary>
    [Key]
    public int mp_conto { get; set; }

    /// <summary>
    /// cod articolo del prodotto (modello, articolo)
    /// </summary>
    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string mp_codart { get; set; } = null!;

    /// <summary>
    /// matricola/rilascio
    /// </summary>
    [Key]
    [StringLength(30)]
    [Unicode(false)]
    public string mp_matric { get; set; } = null!;

    /// <summary>
    /// cod. tipo attività (tabtaco)
    /// </summary>
    [Key]
    public short mp_codtaco { get; set; }

    /// <summary>
    /// descr. 1 dell&apos;atività da eseguire
    /// </summary>
    [Unicode(false)]
    public string? mp_descr1 { get; set; }

    /// <summary>
    /// descr. 2 dell&apos;atività da eseguire
    /// </summary>
    [Unicode(false)]
    public string? mp_descr2 { get; set; }

    /// <summary>
    /// periodicità intervento  A=anno M=mese S=giorno Q=ore T=libero    B=(niente)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mp_period { get; set; } = null!;

    /// <summary>
    /// numero periodi (sempre accettato)
    /// </summary>
    public int mp_nanni { get; set; }

    /// <summary>
    /// tempo standard operazione (hh,dd)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mp_tempstd { get; set; }

    /// <summary>
    /// compreso nel contratto S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mp_dacontr { get; set; } = null!;
}
