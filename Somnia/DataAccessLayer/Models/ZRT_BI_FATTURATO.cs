using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Table("ZRT_BI_FATTURATO")]
public partial class ZRT_BI_FATTURATO
{
    [Key]
    public int ID { get; set; }

    [StringLength(12)]
    [Unicode(false)]
    public string? codditt { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? tb_destpbf { get; set; }

    public int? tm_conto { get; set; }

    [StringLength(60)]
    [Unicode(false)]
    public string? an_descr1 { get; set; }

    [StringLength(60)]
    [Unicode(false)]
    public string? mm_codart { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Alias { get; set; }

    [StringLength(255)]
    [Unicode(false)]
    public string? mm_descr { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal? mm_quant { get; set; }

    [Column(TypeName = "decimal(24, 6)")]
    public decimal? mm_prezzo { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal? mm_scont1 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal? mm_scont2 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal? mm_scont3 { get; set; }

    [Column(TypeName = "money")]
    public decimal? mm_valore { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? tm_alffat { get; set; }

    public int? tm_numfat { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DataFattura { get; set; }

    public int? MeseFattura { get; set; }

    public int? tm_annfat { get; set; }

    [Column(TypeName = "money")]
    public decimal? ValRigaOk { get; set; }

    [Column(TypeName = "money")]
    public decimal? ValRigaProv1Ok { get; set; }

    [Column(TypeName = "money")]
    public decimal? ValRigaProv2Ok { get; set; }

    [Column(TypeName = "money")]
    public decimal? ValRigaProv3Ok { get; set; }

    [Column(TypeName = "money")]
    public decimal? ValRigaProv4Ok { get; set; }

    [Column(TypeName = "money")]
    public decimal? ValRigaProv5Ok { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal? QtaRigaOk { get; set; }

    [StringLength(120)]
    [Unicode(false)]
    public string? tb_descfam { get; set; }

    [StringLength(5)]
    [Unicode(false)]
    public string? an_stato { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? TipoProdotto { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? Ita_Est { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? TipoValFattura { get; set; }

    [StringLength(120)]
    [Unicode(false)]
    public string? Agente_1 { get; set; }

    [StringLength(120)]
    [Unicode(false)]
    public string? Agente_2 { get; set; }

    [StringLength(120)]
    [Unicode(false)]
    public string? Agente_3 { get; set; }

    [StringLength(120)]
    [Unicode(false)]
    public string? Agente_4 { get; set; }

    [StringLength(120)]
    [Unicode(false)]
    public string? Agente_5 { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? tm_dtiniz { get; set; }

    [StringLength(60)]
    [Unicode(false)]
    public string? TipoDatPart { get; set; }

    public int? AnnoDtPart { get; set; }

    [StringLength(60)]
    [Unicode(false)]
    public string? DescTipoDoc { get; set; }

    [Column(TypeName = "money")]
    public decimal? Costo { get; set; }

    [Column(TypeName = "money")]
    public decimal? CostoMP { get; set; }

    [Column(TypeName = "money")]
    public decimal? CostoLavInt { get; set; }

    [Column(TypeName = "money")]
    public decimal? CostoLavEst { get; set; }

    [Column(TypeName = "money")]
    public decimal? LavInt_Ind { get; set; }

    [Column(TypeName = "money")]
    public decimal? Costo_Ind { get; set; }

    [Column(TypeName = "money")]
    public decimal? LavInt_Ind_Calcolato { get; set; }

    [Column(TypeName = "money")]
    public decimal? Costo_Ind_Calcolato { get; set; }

    public double? TempLavIntU { get; set; }
}
