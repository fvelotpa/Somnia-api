using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Driver ripartizione CA
/// </summary>
[Table("tabdriv")]
public partial class tabdriv
{
    /// <summary>
    /// Cod. driver ripartizione
    /// </summary>
    [Key]
    [StringLength(9)]
    [Unicode(false)]
    public string tb_coddriv { get; set; } = null!;

    /// <summary>
    /// descr driver
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string tb_desdriv { get; set; } = null!;

    /// <summary>
    /// tipo &apos;T&apos;=teste,costo personale  M=metri quadri, servizio, A=altro, generici, S = Totale sezione del budget (ex mastro), V = Voce di budget, (ex-conto) C=to costi R=tot ricavi
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tipodrv { get; set; } = null!;

    /// <summary>
    /// Unità di misura (es EUR, ecc.)
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? tb_unmis { get; set; }

    /// <summary>
    /// Per i casi S e V, indica se prendere la somma delle qta o dei valori monetari (negli altri casi sempre V)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_qtaval { get; set; } = null!;

    /// <summary>
    /// cod sezione gruppo all&apos;interno del budget (per driver di tipo &apos;S&apos;)
    /// </summary>
    public short tb_codscbg { get; set; }

    /// <summary>
    /// cod. voce budget (per driver di tipo &apos;V&apos;)
    /// </summary>
    [StringLength(9)]
    [Unicode(false)]
    public string tb_codvoca { get; set; } = null!;
}
