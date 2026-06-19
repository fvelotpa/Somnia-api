using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Aliquote addizionali regionali
/// </summary>
[PrimaryKey("ar_codregi", "ar_annoregi")]
[Table("aliregi")]
public partial class aliregi
{
    /// <summary>
    /// Codice Regione
    /// </summary>
    [Key]
    public short ar_codregi { get; set; }

    /// <summary>
    /// Anno di competenza
    /// </summary>
    [Key]
    public short ar_annoregi { get; set; }

    /// <summary>
    /// Aliquota addiz.reg.normale
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ar_normaliq { get; set; }

    /// <summary>
    /// Aliquota addiz.reg.pensionati e prima casa
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ar_pensaliq { get; set; }

    /// <summary>
    /// Importo fino a cui applic.aliq.pens. e prima casa
    /// </summary>
    [Column(TypeName = "money")]
    public decimal ar_pensimpo { get; set; }

    /// <summary>
    /// Aliquota addiz.reg.disabili
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ar_disaaliq { get; set; }

    /// <summary>
    /// Importo fino a cui applic.aliq.disabili
    /// </summary>
    [Column(TypeName = "money")]
    public decimal ar_disaimpo { get; set; }

    /// <summary>
    /// Aliquota addiz.reg.fino ad un determinato reddito
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ar_finoaliq { get; set; }

    /// <summary>
    /// Importo fino a cui applic.aliq.precedente
    /// </summary>
    [Column(TypeName = "money")]
    public decimal ar_finoimpo { get; set; }

    /// <summary>
    /// Aliquota addiz.reg.oltre il reddito precedente
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ar_oltraliq { get; set; }

    /// <summary>
    /// Aliquota addiz.reg.1&apos; scaglione
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ar_sca1aliq { get; set; }

    /// <summary>
    /// Importo fino a cui applic.aliq.1&apos; scaglione
    /// </summary>
    [Column(TypeName = "money")]
    public decimal ar_sca1impo { get; set; }

    /// <summary>
    /// Aliquota addiz.reg.2&apos; scaglione
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ar_sca2aliq { get; set; }

    /// <summary>
    /// Importo fino a cui applic.aliq.2&apos; scaglione
    /// </summary>
    [Column(TypeName = "money")]
    public decimal ar_sca2impo { get; set; }

    /// <summary>
    /// Aliquota addiz.reg.3&apos; scaglione
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ar_sca3aliq { get; set; }

    /// <summary>
    /// Importo fino a cui applic.aliq.3&apos; scaglione
    /// </summary>
    [Column(TypeName = "money")]
    public decimal ar_sca3impo { get; set; }

    /// <summary>
    /// Aliquota addiz.reg.4&apos; scaglione
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ar_sca4aliq { get; set; }

    /// <summary>
    /// Importo fino a cui applic.aliq.4&apos; scaglione
    /// </summary>
    [Column(TypeName = "money")]
    public decimal ar_sca4impo { get; set; }

    /// <summary>
    /// Aliquota addiz.reg.5&apos; scaglione
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ar_sca5aliq { get; set; }

    /// <summary>
    /// Importo fino a cui applic.aliq.5&apos; scaglione
    /// </summary>
    [Column(TypeName = "money")]
    public decimal ar_sca5impo { get; set; }

    [ForeignKey("ar_codregi")]
    [InverseProperty("aliregis")]
    public virtual tabregi ar_codregiNavigation { get; set; } = null!;
}
