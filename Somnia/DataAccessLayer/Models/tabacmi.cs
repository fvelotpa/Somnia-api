using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// % acconti e imp.minimali
/// </summary>
[PrimaryKey("tb_codacmi", "tb_anno")]
[Table("tabacmi")]
public partial class tabacmi
{
    /// <summary>
    /// Codice elemento
    /// </summary>
    [Key]
    public short tb_codacmi { get; set; }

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
    public string? tb_desacmi { get; set; }

    /// <summary>
    /// % per 2&apos; rata di acconto
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_psecacc { get; set; }

    /// <summary>
    /// imp.minimo sotto il quale non è dovuta la 2&apos; rata di acconto
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_msecacc { get; set; }

    /// <summary>
    /// % per 2&apos; rata di acconto aggiuntiva
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_psecacca { get; set; }

    /// <summary>
    /// imp.minimo sotto il quale non è dovuta la 2&apos; rata di acconto aggiuntiva
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_msecacca { get; set; }

    /// <summary>
    /// % per 1&apos; rata di acconto
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_ppriacc { get; set; }

    /// <summary>
    /// imp.minimo sotto il quale non è dovuta la 1&apos; rata di acconto
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_mpriacc { get; set; }

    /// <summary>
    /// imp.minimo di versamento in acconto
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_mveracc { get; set; }

    /// <summary>
    /// imp.minimo di versamento a saldo
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_mversal { get; set; }

    /// <summary>
    /// imp.minimo di versamento imposte varie
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_mverimp { get; set; }

    /// <summary>
    /// % per versam.tassazione separata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_ptassep { get; set; }

    /// <summary>
    /// imp.minimo di versamento acconto ICI
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_mvericia { get; set; }

    /// <summary>
    /// imp.minimo di versamento saldo ICI
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_mvericis { get; set; }
}
