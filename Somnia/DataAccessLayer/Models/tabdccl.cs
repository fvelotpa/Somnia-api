using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Dati fiscali annuali (Cliente) dei comuni
/// </summary>
[PrimaryKey("tb_coddccl", "tb_anno")]
[Table("tabdccl")]
public partial class tabdccl
{
    /// <summary>
    /// Cod. Comune (cod. fisc)
    /// </summary>
    [Key]
    [StringLength(5)]
    [Unicode(false)]
    public string tb_coddccl { get; set; } = null!;

    /// <summary>
    /// Anno di competenza
    /// </summary>
    [Key]
    public short tb_anno { get; set; }

    /// <summary>
    /// [T30121] % addizionale comunale Irpef
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_clalicom { get; set; }

    /// <summary>
    /// [TE0121] 0=aliq.pertinenze come 1&apos; casa 1=no
    /// </summary>
    public short tb_clflper { get; set; }

    /// <summary>
    /// [           ] 0=non applica deduz.ici se resid.estero 1=si
    /// </summary>
    public short tb_clflest { get; set; }

    /// <summary>
    /// [T10121] c/c postale per bollettini ICI
    /// </summary>
    [StringLength(15)]
    [Unicode(false)]
    public string? tb_clccici { get; set; }

    /// <summary>
    /// [T36P03] detrazione 1&apos; casa se diversa da standard
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_cldetpri { get; set; }

    /// <summary>
    /// [TM0121] importo minimo per versamento ICI 1&apos; rata
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_clminve1 { get; set; }

    /// <summary>
    /// [TN0121] importo minimo per versamento ICI 2&apos; rata
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_clminve2 { get; set; }

    /// <summary>
    /// [T36C01] % abitazione principale
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_clalipri { get; set; }

    /// <summary>
    /// [T36C02] % ordinaria
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_claliord { get; set; }

    /// <summary>
    /// [T36C14] % immob.diversi dalla abitazioni
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_clalinoa { get; set; }

    /// <summary>
    /// [T36C15] % immob.posseduti da enti senza scopo di lucro
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_claliluc { get; set; }

    /// <summary>
    /// [T36C16] % immob.non venduti per imprese edili
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_claliedi { get; set; }

    /// <summary>
    /// [T36C17] % immob.affittati come 1&apos; casa
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_claliaff { get; set; }

    /// <summary>
    /// [T36C18] % immob.non locati
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_clalinlo { get; set; }

    /// <summary>
    /// [T36C19] % terreni agricoli
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_clalitea { get; set; }

    /// <summary>
    /// [T36C20] % aree fabbricabili
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_clalitef { get; set; }

    /// <summary>
    /// [T36C21] 1&apos; % particolare
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_clalip01 { get; set; }

    /// <summary>
    /// [T36C22] 2&apos; % particolare
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_clalip02 { get; set; }

    /// <summary>
    /// [T36C23] 3&apos; % particolare
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_clalip03 { get; set; }

    /// <summary>
    /// [T36C24] 4&apos; % particolare
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_clalip04 { get; set; }

    /// <summary>
    /// [T36C25] 5&apos; % particolare
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_clalip05 { get; set; }

    /// <summary>
    /// [T36C26] 6&apos; % particolare
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_clalip06 { get; set; }

    /// <summary>
    /// [T36C27] 7&apos; % particolare
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_clalip07 { get; set; }

    /// <summary>
    /// [T36C28] 8&apos; % particolare
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_clalip08 { get; set; }

    /// <summary>
    /// [T36P04] 1&apos; detrazione particolare 1&apos; casa
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_cldetp01 { get; set; }

    /// <summary>
    /// [T36P05] 2&apos; detrazione particolare 2&apos; casa
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_cldetp02 { get; set; }

    /// <summary>
    /// [T36P06] 3&apos; detrazione particolare 3&apos; casa
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_cldetp03 { get; set; }

    /// <summary>
    /// [T36P07] 4&apos; detrazione particolare 4&apos; casa
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_cldetp04 { get; set; }

    /// <summary>
    /// [T36P08] 5&apos; detrazione particolare 5&apos; casa
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_cldetp05 { get; set; }

    /// <summary>
    /// [T36P09] 6&apos; detrazione particolare 1&apos; casa
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_cldetp06 { get; set; }

    /// <summary>
    /// [T36P10] 7&apos; detrazione particolare 1&apos; casa
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_cldetp07 { get; set; }

    /// <summary>
    /// [T36P11] 8&apos; detrazione particolare 1&apos; casa
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_cldetp08 { get; set; }

    /// <summary>
    /// [           ] versamento ICI su modello F24 (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_clvf24 { get; set; } = null!;
}
