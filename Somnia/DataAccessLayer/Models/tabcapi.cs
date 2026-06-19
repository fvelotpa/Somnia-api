using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Tipo utili per distinta redd.capitale
/// </summary>
[PrimaryKey("tb_codcapi", "tb_anno")]
[Table("tabcapi")]
public partial class tabcapi
{
    /// <summary>
    /// Codice elemento
    /// </summary>
    [Key]
    public short tb_codcapi { get; set; }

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
    public string? tb_descapi { get; set; }

    /// <summary>
    /// Moltiplicatore credito d&apos;imposta
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_moltip { get; set; }

    /// <summary>
    /// Divisore credito d&apos;imposta
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_diviso { get; set; }

    /// <summary>
    /// Rigo di memorizzazione su modello
    /// </summary>
    public short tb_rigo { get; set; }
}
