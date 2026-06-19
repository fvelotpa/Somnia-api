using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Valori aggiornamenti dichiarazioni
/// </summary>
[PrimaryKey("tb_codaggi", "tb_anno")]
[Table("tabaggi")]
public partial class tabaggi
{
    /// <summary>
    /// Codice elemento
    /// </summary>
    [Key]
    public short tb_codaggi { get; set; }

    /// <summary>
    /// Anno di competenza
    /// </summary>
    [Key]
    public short tb_anno { get; set; }

    /// <summary>
    /// Descrizione
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_desaggi { get; set; }

    /// <summary>
    /// 1&apos; valore numerico
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_valorea { get; set; }

    /// <summary>
    /// 2&apos; valore numerico
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_valoreb { get; set; }

    /// <summary>
    /// 3&apos; valore numerico
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_valorec { get; set; }

    /// <summary>
    /// 4&apos; valore numerico
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_valored { get; set; }

    /// <summary>
    /// 5&apos; valore numerico
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_valoree { get; set; }

    /// <summary>
    /// 6&apos; valore numerico
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_valoref { get; set; }

    /// <summary>
    /// 7&apos; valore numerico
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_valoreg { get; set; }

    /// <summary>
    /// 8&apos; valore numerico
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_valoreh { get; set; }

    /// <summary>
    /// 9&apos; valore numerico
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_valorei { get; set; }

    /// <summary>
    /// 10&apos; valore numerico
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_valorel { get; set; }

    /// <summary>
    /// 11&apos; valore numerico
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_valorem { get; set; }

    /// <summary>
    /// 12&apos; valore numerico
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_valoren { get; set; }

    /// <summary>
    /// 13&apos; valore numerico
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_valoreo { get; set; }

    /// <summary>
    /// 14&apos; valore numerico
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_valorep { get; set; }

    /// <summary>
    /// 15&apos; valore numerico
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_valoreq { get; set; }

    /// <summary>
    /// 16&apos; valore numerico
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_valorer { get; set; }

    /// <summary>
    /// 17&apos; valore numerico
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_valores { get; set; }

    /// <summary>
    /// 18&apos; valore numerico
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_valoret { get; set; }
}
