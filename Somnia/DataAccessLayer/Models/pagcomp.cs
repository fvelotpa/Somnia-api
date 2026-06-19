using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Pagamenti compensi a prof.
/// </summary>
[PrimaryKey("rtp_progr", "rtp_numrata", "codditt")]
[Table("pagcomp")]
public partial class pagcomp
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Identif. del compenso/fattura
    /// </summary>
    [Key]
    public int rtp_progr { get; set; }

    /// <summary>
    /// numero rata
    /// </summary>
    [Key]
    public short rtp_numrata { get; set; }

    /// <summary>
    /// importo effettivamente pagato (riferito a rt_totdoc)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal rtp_imppag { get; set; }

    /// <summary>
    /// Data pagamento
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime rtp_datpag { get; set; }

    /// <summary>
    /// importo ritenuta da versare
    /// </summary>
    [Column(TypeName = "money")]
    public decimal rtp_impritenut { get; set; }

    /// <summary>
    /// importo prev. carico ditta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal rtp_prritendit { get; set; }

    /// <summary>
    /// importo prev. carico percipiente
    /// </summary>
    [Column(TypeName = "money")]
    public decimal rtp_prritenper { get; set; }

    /// <summary>
    /// Data versamento ritenuta
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? rtp_datscad { get; set; }

    /// <summary>
    /// Data vers. ritenuta prev.
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? rtp_prdatscad { get; set; }

    /// <summary>
    /// flag. contab. pagam. compenso
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string rtp_flcont { get; set; } = null!;

    /// <summary>
    /// data reg. pagam. compenso
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? rtp_datreg { get; set; }

    /// <summary>
    /// num. reg. pagam. compenso  ( fin qui 8.0 ...........)
    /// </summary>
    public int rtp_numreg { get; set; }

    /// <summary>
    /// n. riga reg. p.nota
    /// </summary>
    public int rtp_rigareg { get; set; }

    /// <summary>
    /// 1=lavoro autonomo(LA)  2=provvigioni (PR)
    /// </summary>
    public short rtp_7tipo { get; set; }

    /// <summary>
    /// progressivo sequenziale relativo versamento RA (quadro 770/ST)
    /// </summary>
    public int rtp_7prost { get; set; }

    /// <summary>
    /// progressivo sequenziale relativo versamento contrib.previdenziale
    /// </summary>
    public int rtp_7procb { get; set; }

    /// <summary>
    /// progressivo filiale di provenienza
    /// </summary>
    public short rtp_7seqfil { get; set; }

    /// <summary>
    /// anno di competenza stampa certificazione
    /// </summary>
    public short rtp_7annoc { get; set; }

    /// <summary>
    /// indennità a titolo di percezione (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string rtp_7indep { get; set; } = null!;

    /// <summary>
    /// anno diritto percezione
    /// </summary>
    public short rtp_7annop { get; set; }

    /// <summary>
    /// versamento ritenuta d&apos;acconto A=automatico o M=manuale
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string rtp_7verra { get; set; } = null!;

    /// <summary>
    /// codice causale ricorrente/tipo compenso (tabella tabcaus)
    /// </summary>
    public short rtp_7cdcau { get; set; }

    /// <summary>
    /// codice tributo (tabtrib)
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string? rtp_7cdtri { get; set; }

    /// <summary>
    /// aliquota cassa commercialisti (0=non soggetto)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal rtp_7alicom { get; set; }

    /// <summary>
    /// frazione totale fattura
    /// </summary>
    [Column(TypeName = "money")]
    public decimal rtp_7totfat { get; set; }

    /// <summary>
    /// importo iva
    /// </summary>
    [Column(TypeName = "money")]
    public decimal rtp_iva { get; set; }

    /// <summary>
    /// somme non soggette a ritenuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal rtp_nonsogg { get; set; }

    /// <summary>
    /// importo cassa commercialisti (non soggetti RA ma soggetti a Iva)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal rtp_nonsoggiva { get; set; }

    /// <summary>
    /// compenso (imponibile irpef)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal rtp_compens { get; set; }

    /// <summary>
    /// altri previdenziali =  enasarco (solo per PR)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal rtp_altriprev { get; set; }

    /// <summary>
    /// di cui somme non soggette a ritenuta per regime convenzionale
    /// </summary>
    [Column(TypeName = "money")]
    public decimal rtp_7noncon { get; set; }

    /// <summary>
    /// quota provvigioni non soggetta (solo per PR)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal rtp_7quopro { get; set; }

    /// <summary>
    /// ritenute sospese per eventi eccezionali
    /// </summary>
    [Column(TypeName = "money")]
    public decimal rtp_7ritsos { get; set; }

    /// <summary>
    /// imposta enpals
    /// </summary>
    [Column(TypeName = "money")]
    public decimal rtp_7impenp { get; set; }

    /// <summary>
    /// altre somme soggette a ritenuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal rtp_7altsom { get; set; }

    /// <summary>
    /// addizionale regionale trattenuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal rtp_7regtra { get; set; }

    /// <summary>
    /// addizionale regionale sospesa
    /// </summary>
    [Column(TypeName = "money")]
    public decimal rtp_7regsos { get; set; }

    /// <summary>
    /// imponibile anni precedenti
    /// </summary>
    [Column(TypeName = "money")]
    public decimal rtp_7impopr { get; set; }

    /// <summary>
    /// ritenute operate anni precedenti
    /// </summary>
    [Column(TypeName = "money")]
    public decimal rtp_7ritpre { get; set; }

    /// <summary>
    /// imponibile previdenziale (GLA)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal rtp_7imppre { get; set; }

    /// <summary>
    /// aliquota contributo previdenziale (0=non soggetto) (GLA)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal rtp_7alipre { get; set; }

    /// <summary>
    /// codice agevolazione contributiva (GLA tabella 3 delle istruzioni - fisse a programma)
    /// </summary>
    public short rtp_7codage { get; set; }

    /// <summary>
    /// importo agevolazione contributiva (GLA)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal rtp_7impage { get; set; }

    /// <summary>
    /// progressivo movimento in F24 Business
    /// </summary>
    public int rtp_7cdstra { get; set; }

    /// <summary>
    /// generati dati in F24, cioè passato in f24  (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string rtp_7contra { get; set; } = null!;

    /// <summary>
    /// codice sottoconto contabile contributo previdenziale (per contabilizzazione RA)
    /// </summary>
    public int rtp_7cdstpr { get; set; }

    /// <summary>
    /// contributo previdenziale contabilizzato (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string rtp_7contpr { get; set; } = null!;

    /// <summary>
    /// tipo riga pagamento/nota accr.
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string rtp_tipomov { get; set; } = null!;

    /// <summary>
    /// perc. ritenuta fiscale (0=non soggetto)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal rtp_perrite { get; set; }

    /// <summary>
    /// perc. compenso per ritenuta fiscale
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal rtp_percomp { get; set; }

    /// <summary>
    /// perc. ritenuta prev. a carico ditta
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal rtp_prperritedit { get; set; }

    /// <summary>
    /// perc. ritenuta prev. a carico percipiente
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal rtp_prperriteper { get; set; }

    /// <summary>
    /// perc. compenso per ritenta prev.
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal rtp_prpercomp { get; set; }

    /// <summary>
    /// cod. fornitore
    /// </summary>
    public int rtp_conto { get; set; }

    /// <summary>
    /// Cod.Fiscale altro soggetto
    /// </summary>
    [StringLength(16)]
    [Unicode(false)]
    public string? rtp_cfaltrisogg { get; set; }

    /// <summary>
    /// Enasarco carico agente
    /// </summary>
    [Column(TypeName = "money")]
    public decimal rtp_enas { get; set; }

    [ForeignKey("rtp_progr, codditt")]
    [InverseProperty("pagcomps")]
    public virtual ritenut ritenut { get; set; } = null!;
}
