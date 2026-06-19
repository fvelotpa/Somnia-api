using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Tipi riclassificazioni bilancio
/// </summary>
[Table("tabtric")]
public partial class tabtric
{
    /// <summary>
    /// Codice tipo riclassificazione
    /// </summary>
    [Key]
    public short tb_codtric { get; set; }

    /// <summary>
    /// Descrizione tipo riclassificazione
    /// </summary>
    [StringLength(60)]
    [Unicode(false)]
    public string? tb_destric { get; set; }

    /// <summary>
    /// Nome file exel per riclassificazione
    /// </summary>
    [StringLength(50)]
    public string? tb_xslname { get; set; }

    /// <summary>
    /// Tipo riclassificazione : X=su Excel T=tabellare
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tiporic { get; set; } = null!;

    /// <summary>
    /// Tipo riclassificazione tabellare: &apos;A&apos; = altro, &apos;I&apos; = IRAP, &apos;R&apos; = redditi, &apos;S&apos; = studi di settore, &apos;P&apos; = parametri/redditometr
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tipotab { get; set; } = null!;

    /// <summary>
    /// Anno delle dichiarazioni dei redditi relativa (solo per tabellari diversi da &apos;A&apos;)
    /// </summary>
    public short tb_annodic { get; set; }
}
