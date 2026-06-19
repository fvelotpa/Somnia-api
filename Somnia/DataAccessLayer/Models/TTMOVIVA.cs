using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "instid", "mi_datreg", "mi_numreg", "mi_riga", "mi_tregiva", "mi_nregiva")]
[Table("TTMOVIVA")]
public partial class TTMOVIVA
{
    /// <summary>
    /// cod ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    /// <summary>
    /// Data registrazione PN
    /// </summary>
    [Key]
    [Column(TypeName = "datetime")]
    public DateTime mi_datreg { get; set; }

    /// <summary>
    /// Numero Registrazione
    /// </summary>
    [Key]
    public int mi_numreg { get; set; }

    /// <summary>
    /// Riga registrazione
    /// </summary>
    [Key]
    public int mi_riga { get; set; }

    /// <summary>
    /// Tipo registro Iva
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string mi_tregiva { get; set; } = null!;

    /// <summary>
    /// Num. Registro Iva
    /// </summary>
    [Key]
    public short mi_nregiva { get; set; }

    /// <summary>
    /// Cod. Conto cli/forn
    /// </summary>
    public int mi_conto { get; set; }

    /// <summary>
    /// Cod. causale contabile
    /// </summary>
    public short mi_causale { get; set; }

    /// <summary>
    /// anno iva (per collegamento a tabduri)
    /// </summary>
    public short mi_anno { get; set; }

    /// <summary>
    /// alfa (serie) protocollo
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string mi_alfpro { get; set; } = null!;

    /// <summary>
    /// Numero Protocollo
    /// </summary>
    public int mi_numpro { get; set; }

    /// <summary>
    /// Data documento
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? mi_datdoc { get; set; }

    /// <summary>
    /// Serie del n. documento
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string mi_alfdoc { get; set; } = null!;

    /// <summary>
    /// Numero documento
    /// </summary>
    public int mi_numdoc { get; set; }

    /// <summary>
    /// Data conpetenza iva (per liquidazione)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime mi_dtcomiva { get; set; }

    /// <summary>
    /// Dare/Avere
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mi_darave { get; set; } = null!;

    /// <summary>
    /// Importo Iva
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mi_importo { get; set; }

    /// <summary>
    /// Codice Iva
    /// </summary>
    public short mi_codiva { get; set; }

    /// <summary>
    /// Aliquota iva
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mi_aliqiva { get; set; }

    /// <summary>
    /// Perc. Indeducibilita&apos;
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mi_indetr { get; set; }

    /// <summary>
    /// Imponibile
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mi_imponib { get; set; }

    /// <summary>
    /// S/N: iva ad esegibilità differita
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mi_ivadiff { get; set; } = null!;

    /// <summary>
    /// S/N: segnala quali solo fatture intra (o RSM)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mi_ivaintra { get; set; } = null!;

    /// <summary>
    /// S/N: documento che movimenta il monte acquisti
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mi_rivend { get; set; } = null!;

    /// <summary>
    /// S/N: iva non di competenza del periodo
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mi_ivanoper { get; set; } = null!;

    /// <summary>
    /// Rag.sociale/Cognome-Nome (da qui : prelevati da anagra/anasto)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string mi_descr1 { get; set; } = null!;

    /// <summary>
    /// Rag.sociale  (2.a parte)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? mi_descr2 { get; set; }

    /// <summary>
    /// Sede anagrafica:Indirizzo (sede anagrafica = indirizzo 0 ; cod.sede 1)
    /// </summary>
    [StringLength(70)]
    [Unicode(false)]
    public string? mi_indir { get; set; }

    /// <summary>
    ///                         Cap
    /// </summary>
    [StringLength(10)]
    [Unicode(false)]
    public string? mi_cap { get; set; }

    /// <summary>
    ///                         Citta&apos;/localita&apos;
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? mi_citta { get; set; }

    /// <summary>
    ///                         Provincia  (EE se estero)
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string? mi_prov { get; set; }

    /// <summary>
    ///                         Codice stato estero
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? mi_stato { get; set; }

    /// <summary>
    /// Cod.Fiscale
    /// </summary>
    [StringLength(16)]
    [Unicode(false)]
    public string? mi_codfis { get; set; }

    /// <summary>
    /// Partita Iva attribuita in Italia
    /// </summary>
    [StringLength(11)]
    [Unicode(false)]
    public string? mi_pariva { get; set; }

    /// <summary>
    /// Cod. conto 1.a controp. (per costi/rivavi di comtabilità semplificata)
    /// </summary>
    public int mi_conto1 { get; set; }

    /// <summary>
    /// descr. prima contropartita
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? mi_desconto1 { get; set; }

    /// <summary>
    /// importo 1.a contropartita
    /// </summary>
    [Column(TypeName = "money")]
    public decimal? mi_impcont1 { get; set; }

    /// <summary>
    /// Cod. conto 1.a controp.
    /// </summary>
    public int mi_conto2 { get; set; }

    /// <summary>
    /// descr. prima contropartita
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? mi_desconto2 { get; set; }

    /// <summary>
    /// importo 1.a contropartita
    /// </summary>
    [Column(TypeName = "money")]
    public decimal? mi_impcont2 { get; set; }

    /// <summary>
    /// Cod. conto 1.a controp.
    /// </summary>
    public int mi_conto3 { get; set; }

    /// <summary>
    /// descr. prima contropartita
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? mi_desconto3 { get; set; }

    /// <summary>
    /// importo 1.a contropartita
    /// </summary>
    [Column(TypeName = "money")]
    public decimal? mi_impcont3 { get; set; }

    /// <summary>
    /// Cod. conto 1.a controp.
    /// </summary>
    public int mi_conto4 { get; set; }

    /// <summary>
    /// descr. prima contropartita
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? mi_desconto4 { get; set; }

    /// <summary>
    /// importo 1.a contropartita
    /// </summary>
    [Column(TypeName = "money")]
    public decimal? mi_impcont4 { get; set; }

    /// <summary>
    /// Cod. conto 1.a controp.
    /// </summary>
    public int mi_conto5 { get; set; }

    /// <summary>
    /// descr. prima contropartita
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? mi_desconto5 { get; set; }

    /// <summary>
    /// importo 1.a contropartita
    /// </summary>
    [Column(TypeName = "money")]
    public decimal? mi_impcont5 { get; set; }

    /// <summary>
    /// Cod. conto 1.a controp.
    /// </summary>
    public int mi_conto6 { get; set; }

    /// <summary>
    /// descr. prima contropartita
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? mi_desconto6 { get; set; }

    /// <summary>
    /// importo 1.a contropartita
    /// </summary>
    [Column(TypeName = "money")]
    public decimal? mi_impcont6 { get; set; }

    /// <summary>
    /// Cod. conto 1.a controp.
    /// </summary>
    public int mi_conto7 { get; set; }

    /// <summary>
    /// descr. prima contropartita
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? mi_desconto7 { get; set; }

    /// <summary>
    /// importo 1.a contropartita
    /// </summary>
    [Column(TypeName = "money")]
    public decimal? mi_impcont7 { get; set; }

    /// <summary>
    /// Data registrazione in prima nota (pn_datreg)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime mi_datregpn { get; set; }

    /// <summary>
    /// Cod. conto 1.a controp.
    /// </summary>
    public int mi_conto8 { get; set; }

    /// <summary>
    /// descr. prima contropartita
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? mi_desconto8 { get; set; }

    /// <summary>
    /// importo 1.a contropartita
    /// </summary>
    [Column(TypeName = "money")]
    public decimal? mi_impcont8 { get; set; }

    /// <summary>
    /// Cod. conto 1.a controp.
    /// </summary>
    public int mi_conto9 { get; set; }

    /// <summary>
    /// descr. prima contropartita
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? mi_desconto9 { get; set; }

    /// <summary>
    /// importo 1.a contropartita
    /// </summary>
    [Column(TypeName = "money")]
    public decimal? mi_impcont9 { get; set; }

    /// <summary>
    /// Cod. conto 1.a controp.
    /// </summary>
    public int mi_conto10 { get; set; }

    /// <summary>
    /// descr. prima contropartita
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? mi_desconto10 { get; set; }

    /// <summary>
    /// importo 1.a contropartita
    /// </summary>
    [Column(TypeName = "money")]
    public decimal? mi_impcont10 { get; set; }

    /// <summary>
    /// Cod. conto 1.a controp. (per costi/rivavi di comtabilità semplificata)
    /// </summary>
    public int mi_conto11 { get; set; }

    /// <summary>
    /// descr. prima contropartita
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? mi_desconto11 { get; set; }

    /// <summary>
    /// importo 1.a contropartita
    /// </summary>
    [Column(TypeName = "money")]
    public decimal? mi_impcont11 { get; set; }

    /// <summary>
    /// Cod. conto 1.a controp.
    /// </summary>
    public int mi_conto12 { get; set; }

    /// <summary>
    /// descr. prima contropartita
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? mi_desconto12 { get; set; }

    /// <summary>
    /// importo 1.a contropartita
    /// </summary>
    [Column(TypeName = "money")]
    public decimal? mi_impcont12 { get; set; }

    /// <summary>
    /// Cod. conto 1.a controp.
    /// </summary>
    public int mi_conto13 { get; set; }

    /// <summary>
    /// descr. prima contropartita
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? mi_desconto13 { get; set; }

    /// <summary>
    /// importo 1.a contropartita
    /// </summary>
    [Column(TypeName = "money")]
    public decimal? mi_impcont13 { get; set; }

    /// <summary>
    /// Cod. conto 1.a controp.
    /// </summary>
    public int mi_conto14 { get; set; }

    /// <summary>
    /// descr. prima contropartita
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? mi_desconto14 { get; set; }

    /// <summary>
    /// importo 1.a contropartita
    /// </summary>
    [Column(TypeName = "money")]
    public decimal? mi_impcont14 { get; set; }

    /// <summary>
    /// Cod. conto 1.a controp.
    /// </summary>
    public int mi_conto15 { get; set; }

    /// <summary>
    /// descr. prima contropartita
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? mi_desconto15 { get; set; }

    /// <summary>
    /// importo 1.a contropartita
    /// </summary>
    [Column(TypeName = "money")]
    public decimal? mi_impcont15 { get; set; }

    /// <summary>
    /// Cod. conto 1.a controp.
    /// </summary>
    public int mi_conto16 { get; set; }

    /// <summary>
    /// descr. prima contropartita
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? mi_desconto16 { get; set; }

    /// <summary>
    /// importo 1.a contropartita
    /// </summary>
    [Column(TypeName = "money")]
    public decimal? mi_impcont16 { get; set; }

    /// <summary>
    /// Cod. conto 1.a controp.
    /// </summary>
    public int mi_conto17 { get; set; }

    /// <summary>
    /// descr. prima contropartita
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? mi_desconto17 { get; set; }

    /// <summary>
    /// importo 1.a contropartita
    /// </summary>
    [Column(TypeName = "money")]
    public decimal? mi_impcont17 { get; set; }

    /// <summary>
    /// Cod. conto 1.a controp.
    /// </summary>
    public int mi_conto18 { get; set; }

    /// <summary>
    /// descr. prima contropartita
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? mi_desconto18 { get; set; }

    /// <summary>
    /// importo 1.a contropartita
    /// </summary>
    [Column(TypeName = "money")]
    public decimal? mi_impcont18 { get; set; }

    /// <summary>
    /// Cod. conto 1.a controp.
    /// </summary>
    public int mi_conto19 { get; set; }

    /// <summary>
    /// descr. prima contropartita
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? mi_desconto19 { get; set; }

    /// <summary>
    /// importo 1.a contropartita
    /// </summary>
    [Column(TypeName = "money")]
    public decimal? mi_impcont19 { get; set; }

    /// <summary>
    /// Cod. conto 1.a controp.
    /// </summary>
    public int mi_conto20 { get; set; }

    /// <summary>
    /// descr. prima contropartita
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? mi_desconto20 { get; set; }

    /// <summary>
    /// importo 1.a contropartita
    /// </summary>
    [Column(TypeName = "money")]
    public decimal? mi_impcont20 { get; set; }
}
