using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Dettaglio chiusura di cassa
/// </summary>
[PrimaryKey("codditt", "cd_progr", "cd_causale")]
[Table("rechiuscd")]
public partial class rechiuscd
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// identificativo record
    /// </summary>
    [Key]
    public int cd_progr { get; set; }

    /// <summary>
    /// Causale moviment: &apos;F&apos;=Prelievo fondo dalla cassa;&apos;V&apos;=Versametno fondo nella cassa;&apos;P&apos;=Prelievo (altri pagamenti);&apos;A&apos;=Aggiunta(altri incassi);&apos;I&apos;=Incasso credito precedente;&apos;T&apos;=Saldo Chiusura;&apos;S&apos;=Saldo Precedente;&apos;D&apos;=Incasso da Doc;&apos;N&apos;=Pag da Doc
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string cd_causale { get; set; } = null!;

    /// <summary>
    /// contanti totali in valuta base (0)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal cd_contanti { get; set; }

    /// <summary>
    /// assegni
    /// </summary>
    [Column(TypeName = "money")]
    public decimal cd_assegni { get; set; }

    /// <summary>
    /// bancomat
    /// </summary>
    [Column(TypeName = "money")]
    public decimal cd_bancomat { get; set; }

    /// <summary>
    /// buoni pasto
    /// </summary>
    [Column(TypeName = "money")]
    public decimal cd_buonipasto { get; set; }

    /// <summary>
    /// finanziamento
    /// </summary>
    [Column(TypeName = "money")]
    public decimal cd_finanziamento { get; set; }

    /// <summary>
    /// carte di credito
    /// </summary>
    [Column(TypeName = "money")]
    public decimal cd_cartecredito { get; set; }

    /// <summary>
    /// altro
    /// </summary>
    [Column(TypeName = "money")]
    public decimal cd_altro { get; set; }

    /// <summary>
    /// totale
    /// </summary>
    [Column(TypeName = "money")]
    public decimal cd_totale { get; set; }

    /// <summary>
    /// contanti nella valuta base (0)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal cd_contnoval { get; set; }

    /// <summary>
    /// contanti nella valuta 1
    /// </summary>
    [Column(TypeName = "money")]
    public decimal cd_contval1 { get; set; }

    /// <summary>
    /// contanti nella valuta 2
    /// </summary>
    [Column(TypeName = "money")]
    public decimal cd_contval2 { get; set; }

    /// <summary>
    /// contanti nella valuta 3
    /// </summary>
    [Column(TypeName = "money")]
    public decimal cd_contval3 { get; set; }

    /// <summary>
    /// contanti nella valuta 4
    /// </summary>
    [Column(TypeName = "money")]
    public decimal cd_contval4 { get; set; }

    /// <summary>
    /// contanti nella valuta 5
    /// </summary>
    [Column(TypeName = "money")]
    public decimal cd_contval5 { get; set; }

    /// <summary>
    /// Tessera
    /// </summary>
    [Column(TypeName = "money")]
    public decimal cd_tessera { get; set; }

    /// <summary>
    /// Buoni sconto
    /// </summary>
    [Column(TypeName = "money")]
    public decimal cd_buonisconto { get; set; }

    /// <summary>
    /// Gift Card
    /// </summary>
    [Column(TypeName = "money")]
    public decimal cd_giftcard { get; set; }
}
