using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Tipologie di CDC, di commesse, ecc per appl. schemi
/// </summary>
[Table("tabtcdc")]
public partial class tabtcdc
{
    /// <summary>
    /// Cod. tipologia cdc/commessa/ecc.
    /// </summary>
    [Key]
    public short tb_codtcdc { get; set; }

    /// <summary>
    /// tipo rk , entità a cui si applica E=centro C=commessa L=linea-prodoto D=divisione S=stab-fil-negozio A= art K=cli
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tipork { get; set; } = null!;

    /// <summary>
    /// Descrizione tipologia
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_destcdc { get; set; }

    /// <summary>
    /// Tipo di Centro(o di commessa) P=princip/produttivo A=ausil./supporto C=comune/generali struttura indiretta   F=fittizio &apos; ---   S= di servizio o struttura diretta(?) (se comm: produttiva P, non prod: S)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_ttipcena { get; set; } = null!;

    /// <summary>
    /// ordine di calcolo dei ribaltamenti (0-999)
    /// </summary>
    public short tb_ordinec { get; set; }

    /// <summary>
    /// assegna liv. professionali S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_assqpro { get; set; } = null!;
}
