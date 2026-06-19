using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "md_coddb", "md_riga", "codditt")]
[Table("TTMOVDIS")]
[Index("md_tipofigl", Name = "TTMOVDIS_key4")]
[Index("md_codfigli", "md_coddb", Name = "TTMOVDIS_md_keysec")]
[Index("md_coddb", "md_codfigli", Name = "TTMOVDIS_md_keyter")]
public partial class TTMOVDI
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    /// <summary>
    /// cod. distinta base
    /// </summary>
    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string md_coddb { get; set; } = null!;

    /// <summary>
    /// progressivo riga
    /// </summary>
    [Key]
    [Column(TypeName = "decimal(27, 9)")]
    public decimal md_riga { get; set; }

    /// <summary>
    /// cod. componente (=figlio)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string md_codfigli { get; set; } = null!;

    /// <summary>
    /// unità misura tecnica
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string md_unmis { get; set; } = null!;

    /// <summary>
    /// quantità di impiegi in um tecnica
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal md_quant { get; set; }

    /// <summary>
    /// unità misura principale articolo figlio
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string md_ump { get; set; } = null!;

    /// <summary>
    /// quantità di impiego in ump
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal md_quantump { get; set; }

    /// <summary>
    /// tipo componente
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? md_tipofigl { get; set; }

    /// <summary>
    /// quantità di sfrido (in ump)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal md_sfrido { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string md_sottopr { get; set; } = null!;

    /// <summary>
    /// per quante unità di prodotto (default 1)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal md_perpz { get; set; }

    /// <summary>
    /// note
    /// </summary>
    [Unicode(false)]
    public string? md_note { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? md_formula { get; set; }

    /// <summary>
    /// Data inizio validità
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime md_dtinval { get; set; }

    /// <summary>
    /// Data fine validità
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime md_dtfival { get; set; }

    /// <summary>
    /// Provenienza (M=mag. C=forn. dal cliente T=terzista o F=fornit. o U=forn. dal terzista)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string md_proven { get; set; } = null!;

    /// <summary>
    /// magazzino  di  provienienza, oppure fornitore = -1
    /// </summary>
    public short md_codmaga { get; set; }

    /// <summary>
    /// ulteriore magazzino di provenienza oppure fornitore = -1
    /// </summary>
    public short md_ultmaga { get; set; }

    /// <summary>
    /// opzione per n. commessa (0=sempre)
    /// </summary>
    public int md_commeca { get; set; }

    /// <summary>
    /// Solo per gli articoli (per varianti opzioni)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string md_filtart { get; set; } = null!;

    /// <summary>
    /// Solo per gli articoli padre finale (per varianti/opzioni a propagazione)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string md_filtart2 { get; set; } = null!;

    /// <summary>
    /// coefficente di pianificazione (per varianti/opzioni)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal md_perpian { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal md_perpian2 { get; set; }

    /// <summary>
    /// ritardo (in gg) rispetto Ready for release
    /// </summary>
    public short md_ritardo { get; set; }

    /// <summary>
    /// fase in cui viene usato (inutilizzato per ora)
    /// </summary>
    public short md_faseiniz { get; set; }

    public int? md_coclie { get; set; }

    public int md_lottoin { get; set; }

    public int md_lottofi { get; set; }

    /// <summary>
    /// Misura 1
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal md_misura1 { get; set; }

    /// <summary>
    /// Misura 2
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal md_misura2 { get; set; }

    /// <summary>
    /// Misura 3
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal md_misura3 { get; set; }

    /// <summary>
    /// Interrompi albero N=normale S=Interrompi albero F=legame fantasma
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string md_interr { get; set; } = null!;

    [StringLength(255)]
    [Unicode(false)]
    public string? md_desfigli { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? md_desmaga { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? md_desumaga { get; set; }

    [StringLength(40)]
    [Unicode(false)]
    public string? md_descommeca { get; set; }

    /// <summary>
    /// fase ass. al figlio (solo per figli gest. a fasi)
    /// </summary>
    public short md_fasefigli { get; set; }

    [StringLength(40)]
    [Unicode(false)]
    public string? md_desfasef { get; set; }

    /// <summary>
    /// des fase inizio
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? md_desfasein { get; set; }

    [StringLength(255)]
    [Unicode(false)]
    public string? md_desint { get; set; }
}
