using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Aliquote acconti/saldo Irap
/// </summary>
[PrimaryKey("tb_codiraa", "tb_anno")]
[Table("tabiraa")]
public partial class tabiraa
{
    /// <summary>
    /// Codice elemento
    /// </summary>
    [Key]
    public short tb_codiraa { get; set; }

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
    public string? tb_desiraa { get; set; }

    /// <summary>
    /// Aliquota per primo acconto
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_aliqupri { get; set; }

    /// <summary>
    /// Importo minimo per calcolare primo acconto
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_minpri { get; set; }

    /// <summary>
    /// Aliquota per secondo acconto
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_aliqusec { get; set; }

    /// <summary>
    /// Importo minimo per calcolare secondo acconto
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_minsec { get; set; }

    /// <summary>
    /// Importo minimo del versamento a saldo
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_minsal { get; set; }

    /// <summary>
    /// Importo minimo del versamento in acconto
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_minacc { get; set; }
}
