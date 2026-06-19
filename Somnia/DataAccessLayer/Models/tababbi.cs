using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "tb_codabbi")]
[Table("tababbi")]
public partial class tababbi
{
    /// <summary>
    /// cod. ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Cod. Abbinamento Taglie
    /// </summary>
    [Key]
    public short tb_codabbi { get; set; }

    /// <summary>
    /// Descr. Abbinamento Taglie
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string tb_desabbi { get; set; } = null!;

    /// <summary>
    /// Cod. Scala Taglie Padre
    /// </summary>
    public short tb_codtaglp { get; set; }

    /// <summary>
    /// Cod. Scala Taglie Figlio
    /// </summary>
    public short tb_codtaglf { get; set; }

    /// <summary>
    /// Cod. Variante Figlio
    /// </summary>
    [StringLength(6)]
    [Unicode(false)]
    public string tb_codvarf { get; set; } = null!;

    /// <summary>
    /// taglia abbinata del figlio
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string tb_tagliaf1 { get; set; } = null!;

    /// <summary>
    /// indice taglia abbinata del figlio
    /// </summary>
    public short tb_indtaglf1 { get; set; }

    /// <summary>
    /// valore variante abbinata del figlio
    /// </summary>
    [StringLength(8)]
    [Unicode(false)]
    public string tb_codvarf1 { get; set; } = null!;

    /// <summary>
    /// taglia abbinata del figlio
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string tb_tagliaf2 { get; set; } = null!;

    /// <summary>
    /// indice taglia abbinata del figlio
    /// </summary>
    public short tb_indtaglf2 { get; set; }

    /// <summary>
    /// valore variante abbinata del figlio
    /// </summary>
    [StringLength(8)]
    [Unicode(false)]
    public string tb_codvarf2 { get; set; } = null!;

    /// <summary>
    /// taglia abbinata del figlio
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string tb_tagliaf3 { get; set; } = null!;

    /// <summary>
    /// indice taglia abbinata del figlio
    /// </summary>
    public short tb_indtaglf3 { get; set; }

    /// <summary>
    /// valore variante abbinata del figlio
    /// </summary>
    [StringLength(8)]
    [Unicode(false)]
    public string tb_codvarf3 { get; set; } = null!;

    /// <summary>
    /// taglia abbinata del figlio
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string tb_tagliaf4 { get; set; } = null!;

    /// <summary>
    /// indice taglia abbinata del figlio
    /// </summary>
    public short tb_indtaglf4 { get; set; }

    /// <summary>
    /// valore variante abbinata del figlio
    /// </summary>
    [StringLength(8)]
    [Unicode(false)]
    public string tb_codvarf4 { get; set; } = null!;

    /// <summary>
    /// taglia abbinata del figlio
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string tb_tagliaf5 { get; set; } = null!;

    /// <summary>
    /// indice taglia abbinata del figlio
    /// </summary>
    public short tb_indtaglf5 { get; set; }

    /// <summary>
    /// valore variante abbinata del figlio
    /// </summary>
    [StringLength(8)]
    [Unicode(false)]
    public string tb_codvarf5 { get; set; } = null!;

    /// <summary>
    /// taglia abbinata del figlio
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string tb_tagliaf6 { get; set; } = null!;

    /// <summary>
    /// indice taglia abbinata del figlio
    /// </summary>
    public short tb_indtaglf6 { get; set; }

    /// <summary>
    /// valore variante abbinata del figlio
    /// </summary>
    [StringLength(8)]
    [Unicode(false)]
    public string tb_codvarf6 { get; set; } = null!;

    /// <summary>
    /// taglia abbinata del figlio
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string tb_tagliaf7 { get; set; } = null!;

    /// <summary>
    /// indice taglia abbinata del figlio
    /// </summary>
    public short tb_indtaglf7 { get; set; }

    /// <summary>
    /// valore variante abbinata del figlio
    /// </summary>
    [StringLength(8)]
    [Unicode(false)]
    public string tb_codvarf7 { get; set; } = null!;

    /// <summary>
    /// taglia abbinata del figlio
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string tb_tagliaf8 { get; set; } = null!;

    /// <summary>
    /// indice taglia abbinata del figlio
    /// </summary>
    public short tb_indtaglf8 { get; set; }

    /// <summary>
    /// valore variante abbinata del figlio
    /// </summary>
    [StringLength(8)]
    [Unicode(false)]
    public string tb_codvarf8 { get; set; } = null!;

    /// <summary>
    /// taglia abbinata del figlio
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string tb_tagliaf9 { get; set; } = null!;

    /// <summary>
    /// indice taglia abbinata del figlio
    /// </summary>
    public short tb_indtaglf9 { get; set; }

    /// <summary>
    /// valore variante abbinata del figlio
    /// </summary>
    [StringLength(8)]
    [Unicode(false)]
    public string tb_codvarf9 { get; set; } = null!;

    /// <summary>
    /// taglia abbinata del figlio
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string tb_tagliaf10 { get; set; } = null!;

    /// <summary>
    /// indice taglia abbinata del figlio
    /// </summary>
    public short tb_indtaglf10 { get; set; }

    /// <summary>
    /// valore variante abbinata del figlio
    /// </summary>
    [StringLength(8)]
    [Unicode(false)]
    public string tb_codvarf10 { get; set; } = null!;

    /// <summary>
    /// taglia abbinata del figlio
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string tb_tagliaf11 { get; set; } = null!;

    /// <summary>
    /// indice taglia abbinata del figlio
    /// </summary>
    public short tb_indtaglf11 { get; set; }

    /// <summary>
    /// valore variante abbinata del figlio
    /// </summary>
    [StringLength(8)]
    [Unicode(false)]
    public string tb_codvarf11 { get; set; } = null!;

    /// <summary>
    /// taglia abbinata del figlio
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string tb_tagliaf12 { get; set; } = null!;

    /// <summary>
    /// indice taglia abbinata del figlio
    /// </summary>
    public short tb_indtaglf12 { get; set; }

    /// <summary>
    /// valore variante abbinata del figlio
    /// </summary>
    [StringLength(8)]
    [Unicode(false)]
    public string tb_codvarf12 { get; set; } = null!;

    /// <summary>
    /// taglia abbinata del figlio
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string tb_tagliaf13 { get; set; } = null!;

    /// <summary>
    /// indice taglia abbinata del figlio
    /// </summary>
    public short tb_indtaglf13 { get; set; }

    /// <summary>
    /// valore variante abbinata del figlio
    /// </summary>
    [StringLength(8)]
    [Unicode(false)]
    public string tb_codvarf13 { get; set; } = null!;

    /// <summary>
    /// taglia abbinata del figlio
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string tb_tagliaf14 { get; set; } = null!;

    /// <summary>
    /// indice taglia abbinata del figlio
    /// </summary>
    public short tb_indtaglf14 { get; set; }

    /// <summary>
    /// valore variante abbinata del figlio
    /// </summary>
    [StringLength(8)]
    [Unicode(false)]
    public string tb_codvarf14 { get; set; } = null!;

    /// <summary>
    /// taglia abbinata del figlio
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string tb_tagliaf15 { get; set; } = null!;

    /// <summary>
    /// indice taglia abbinata del figlio
    /// </summary>
    public short tb_indtaglf15 { get; set; }

    /// <summary>
    /// valore variante abbinata del figlio
    /// </summary>
    [StringLength(8)]
    [Unicode(false)]
    public string tb_codvarf15 { get; set; } = null!;

    /// <summary>
    /// taglia abbinata del figlio
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string tb_tagliaf16 { get; set; } = null!;

    /// <summary>
    /// indice taglia abbinata del figlio
    /// </summary>
    public short tb_indtaglf16 { get; set; }

    /// <summary>
    /// valore variante abbinata del figlio
    /// </summary>
    [StringLength(8)]
    [Unicode(false)]
    public string tb_codvarf16 { get; set; } = null!;

    /// <summary>
    /// taglia abbinata del figlio
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string tb_tagliaf17 { get; set; } = null!;

    /// <summary>
    /// indice taglia abbinata del figlio
    /// </summary>
    public short tb_indtaglf17 { get; set; }

    /// <summary>
    /// valore variante abbinata del figlio
    /// </summary>
    [StringLength(8)]
    [Unicode(false)]
    public string tb_codvarf17 { get; set; } = null!;

    /// <summary>
    /// taglia abbinata del figlio
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string tb_tagliaf18 { get; set; } = null!;

    /// <summary>
    /// indice taglia abbinata del figlio
    /// </summary>
    public short tb_indtaglf18 { get; set; }

    /// <summary>
    /// valore variante abbinata del figlio
    /// </summary>
    [StringLength(8)]
    [Unicode(false)]
    public string tb_codvarf18 { get; set; } = null!;

    /// <summary>
    /// taglia abbinata del figlio
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string tb_tagliaf19 { get; set; } = null!;

    /// <summary>
    /// indice taglia abbinata del figlio
    /// </summary>
    public short tb_indtaglf19 { get; set; }

    /// <summary>
    /// valore variante abbinata del figlio
    /// </summary>
    [StringLength(8)]
    [Unicode(false)]
    public string tb_codvarf19 { get; set; } = null!;

    /// <summary>
    /// taglia abbinata del figlio
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string tb_tagliaf20 { get; set; } = null!;

    /// <summary>
    /// indice taglia abbinata del figlio
    /// </summary>
    public short tb_indtaglf20 { get; set; }

    /// <summary>
    /// valore variante abbinata del figlio
    /// </summary>
    [StringLength(8)]
    [Unicode(false)]
    public string tb_codvarf20 { get; set; } = null!;

    /// <summary>
    /// taglia abbinata del figlio
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string tb_tagliaf21 { get; set; } = null!;

    /// <summary>
    /// indice taglia abbinata del figlio
    /// </summary>
    public short tb_indtaglf21 { get; set; }

    /// <summary>
    /// valore variante abbinata del figlio
    /// </summary>
    [StringLength(8)]
    [Unicode(false)]
    public string tb_codvarf21 { get; set; } = null!;

    /// <summary>
    /// taglia abbinata del figlio
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string tb_tagliaf22 { get; set; } = null!;

    /// <summary>
    /// indice taglia abbinata del figlio
    /// </summary>
    public short tb_indtaglf22 { get; set; }

    /// <summary>
    /// valore variante abbinata del figlio
    /// </summary>
    [StringLength(8)]
    [Unicode(false)]
    public string tb_codvarf22 { get; set; } = null!;

    /// <summary>
    /// taglia abbinata del figlio
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string tb_tagliaf23 { get; set; } = null!;

    /// <summary>
    /// indice taglia abbinata del figlio
    /// </summary>
    public short tb_indtaglf23 { get; set; }

    /// <summary>
    /// valore variante abbinata del figlio
    /// </summary>
    [StringLength(8)]
    [Unicode(false)]
    public string tb_codvarf23 { get; set; } = null!;

    /// <summary>
    /// taglia abbinata del figlio
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string tb_tagliaf24 { get; set; } = null!;

    /// <summary>
    /// indice taglia abbinata del figlio
    /// </summary>
    public short tb_indtaglf24 { get; set; }

    /// <summary>
    /// valore variante abbinata del figlio
    /// </summary>
    [StringLength(8)]
    [Unicode(false)]
    public string tb_codvarf24 { get; set; } = null!;
}
