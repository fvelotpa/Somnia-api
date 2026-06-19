using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "tm_tipork", "tm_anno", "tm_serie", "tm_numdoc", "tm_datdoc", "mm_riga", "mm_codart")]
[Table("ZRS_FATTURATO")]
public partial class ZRS_FATTURATO
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string tm_tipork { get; set; } = null!;

    [Key]
    public short tm_anno { get; set; }

    [Key]
    [StringLength(3)]
    [Unicode(false)]
    public string tm_serie { get; set; } = null!;

    [Key]
    public int tm_numdoc { get; set; }

    [Key]
    [Column(TypeName = "datetime")]
    public DateTime tm_datdoc { get; set; }

    public int? MeseDOC { get; set; }

    public short? tm_tipobf { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? tb_destpbf { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? tm_riferim { get; set; }

    public int? tm_conto { get; set; }

    [StringLength(120)]
    [Unicode(false)]
    public string? an_descr1 { get; set; }

    [Key]
    public int mm_riga { get; set; }

    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string mm_codart { get; set; } = null!;

    [StringLength(50)]
    [Unicode(false)]
    public string? Alias { get; set; }

    [StringLength(120)]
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
    public string? TipoDoc { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string? tm_alffat { get; set; }

    public int? tm_numfat { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DataFattura { get; set; }

    public int? MeseFattura { get; set; }

    public short? tm_annfat { get; set; }

    [Column(TypeName = "money")]
    public decimal? carsca { get; set; }

    [Column(TypeName = "money")]
    public decimal? carsca2 { get; set; }

    [Column(TypeName = "money")]
    public decimal? Imponibile_Fat { get; set; }

    [Column(TypeName = "money")]
    public decimal? Imposta_Fat { get; set; }

    [Column(TypeName = "money")]
    public decimal? ValRigaOk { get; set; }

    [Column(TypeName = "money")]
    public decimal? Prov_1_Perc { get; set; }

    [Column(TypeName = "money")]
    public decimal? ValRigaProv1Ok { get; set; }

    [Column(TypeName = "money")]
    public decimal? Prov_2_Perc { get; set; }

    [Column(TypeName = "money")]
    public decimal? ValRigaProv2Ok { get; set; }

    [Column(TypeName = "money")]
    public decimal? Prov_3_Perc { get; set; }

    [Column(TypeName = "money")]
    public decimal? ValRigaProv3Ok { get; set; }

    [Column(TypeName = "money")]
    public decimal? Prov_4_Perc { get; set; }

    [Column(TypeName = "money")]
    public decimal? ValRigaProv4Ok { get; set; }

    [Column(TypeName = "money")]
    public decimal? Prov_5_Perc { get; set; }

    [Column(TypeName = "money")]
    public decimal? ValRigaProv5Ok { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal? QtaRigaOk { get; set; }

    [StringLength(4)]
    [Unicode(false)]
    public string? tb_codcfam { get; set; }

    [StringLength(60)]
    [Unicode(false)]
    public string? tb_descfam { get; set; }

    [StringLength(10)]
    public string? an_stato { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? TipoProdotto { get; set; }

    [StringLength(10)]
    public string? Ita_Est { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? TipoValFattura { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? mm_stasino { get; set; }

    public short? mm_causale { get; set; }

    public short? mm_codiva { get; set; }

    [StringLength(60)]
    [Unicode(false)]
    public string? tb_desciva { get; set; }

    public short? mm_controp { get; set; }

    public short? tb_codpaga { get; set; }

    [StringLength(120)]
    [Unicode(false)]
    public string? tb_despaga { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? ar_makebuy { get; set; }

    public short? an_agente { get; set; }

    public short? CodAge_1 { get; set; }

    [StringLength(120)]
    [Unicode(false)]
    public string? Agente_1 { get; set; }

    public short? CodAge_2 { get; set; }

    [StringLength(120)]
    [Unicode(false)]
    public string? Agente_2 { get; set; }

    public short? CodAge_3 { get; set; }

    [StringLength(120)]
    [Unicode(false)]
    public string? Agente_3 { get; set; }

    public short? CodAge_4 { get; set; }

    [StringLength(120)]
    [Unicode(false)]
    public string? Agente_4 { get; set; }

    public short? CodAge_5 { get; set; }

    [StringLength(120)]
    [Unicode(false)]
    public string? Agente_5 { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? tm_dtiniz { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? TipoDatPart { get; set; }

    public short? AnnoDtPart { get; set; }

    [StringLength(50)]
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

    [StringLength(120)]
    [Unicode(false)]
    public string? an_indir { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? an_cap { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? an_citta { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? an_email { get; set; }

    [StringLength(18)]
    [Unicode(false)]
    public string? an_telef { get; set; }

    [StringLength(18)]
    [Unicode(false)]
    public string? an_faxtlx { get; set; }

    public double? TempLavIntU { get; set; }

    public double? LavInt_Ind { get; set; }

    public double? Costo_Ind { get; set; }

    public double? LavInt_Ind_Calcolato { get; set; }

    public double? Costo_Ind_Calcolato { get; set; }
}
