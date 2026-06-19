using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Righe distinta base
/// </summary>
[PrimaryKey("md_coddb", "md_riga", "codditt")]
[Index("md_codfigli", "codditt", Name = "movdis_key7")]
[Index("md_codfigli", "md_coddb", Name = "movdis_md_keysec")]
[Index("md_coddb", "md_codfigli", Name = "movdis_md_keyter")]
public partial class movdi
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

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
    [StringLength(18)]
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
    /// fase in cui viene usato(solo per padri gest. a fasi)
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

    /// <summary>
    /// fase ass. al figlio (solo per figli gest. a fasi)
    /// </summary>
    public short md_fasefigli { get; set; }

    /// <summary>
    /// Cod. Formula per coeff. di consumo --&gt; CONFPROC
    /// </summary>
    public int md_formqta { get; set; }

    /// <summary>
    /// Cod. Formula per det. mis. 1 --&gt; CONFPROC
    /// </summary>
    public int md_formmis1 { get; set; }

    /// <summary>
    /// Cod. Formula per det. mis. 2 --&gt; CONFPROC
    /// </summary>
    public int md_formmis2 { get; set; }

    /// <summary>
    /// Cod. Formula per det. mis. 3 --&gt; CONFPROC
    /// </summary>
    public int md_formmis3 { get; set; }

    /// <summary>
    /// Cod. Funzione (restituisce true/false) per validità legame nella configurazione (sostituisce movdicas) --&gt; CONFPROC
    /// </summary>
    public int md_fvallegame { get; set; }

    /// <summary>
    /// Cod. Formula per det. istanza oggetto configurato --&gt; CONFPROC
    /// </summary>
    public int md_fistanza { get; set; }

    /// <summary>
    /// Flag legame aperto (CP3) S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string md_fllapcp3 { get; set; } = null!;

    /// <summary>
    /// Flag convers. categorie (CP3) S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string md_flconvccp3 { get; set; } = null!;

    /// <summary>
    /// Flag quantità variabile  (CP3) S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string md_flqtavcp3 { get; set; } = null!;

    /// <summary>
    /// Flag di richiamo per la quantità calcolata  (CP3) S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string md_flqtaccp3 { get; set; } = null!;

    /// <summary>
    /// moltiplicatore formula (CP3) -0,1, 0, 10, 100 ecc.
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal md_moltform { get; set; }

    /// <summary>
    /// note fattore moltiplicativo (CP3)
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? md_notemolt { get; set; }

    /// <summary>
    /// tipo legame Taglie/colori : Blank=normale B=eredita col_padre C=abbina taglia e eredita colore D=col_abbinato (-&gt;tabella) E=eredita taglie e abb. colore  F=eredita_col_e_taglie G=abbina taglie e colori
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string md_tctipo { get; set; } = null!;

    /// <summary>
    /// NON USATO (Codice ident. Variante colore figlio (per i tipi C ))
    /// </summary>
    [StringLength(8)]
    [Unicode(false)]
    public string md_tccodvar { get; set; } = null!;

    /// <summary>
    /// Descr.  taglia del padre, come filtro (per i tipi E)
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string md_tctaglia { get; set; } = null!;

    /// <summary>
    /// Indice taglia padre, come filtro (per i tipi E)
    /// </summary>
    public short md_tcindtagl { get; set; }

    /// <summary>
    /// cod. scala taglia del padre
    /// </summary>
    public short md_tccodtap { get; set; }

    /// <summary>
    /// cod. scala taglia del figlio
    /// </summary>
    public short md_tccodtaf { get; set; }

    /// <summary>
    /// Data inserimento/ult. aggiornamento
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime md_ultagg { get; set; }

    /// <summary>
    /// Nome operatore ultimo aggiornamento
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string md_opnome { get; set; } = null!;

    [StringLength(20)]
    [Unicode(false)]
    public string? md_x_spdato01 { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? md_x_spdato02 { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? md_x_spdato03 { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? md_x_spdato04 { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? md_x_spdato05 { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? md_x_spdato06 { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? md_x_spdato07 { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? md_x_spdato08 { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? md_x_spdato09 { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? md_x_spdato10 { get; set; }

    /// <summary>
    /// Aggiorna riga (CP2)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string md_aggcp2 { get; set; } = null!;

    /// <summary>
    /// Valido dalla versione
    /// </summary>
    [StringLength(10)]
    [Unicode(false)]
    public string md_davers { get; set; } = null!;

    /// <summary>
    /// Valido fino alla versione
    /// </summary>
    [StringLength(10)]
    [Unicode(false)]
    public string md_avers { get; set; } = null!;

    /// <summary>
    /// Cod. Formula per det. abbinamento scelte --&gt; CONFPROC
    /// </summary>
    public int md_fabbina { get; set; }

    /// <summary>
    /// cod. ciclo
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string md_codcicl { get; set; } = null!;

    /// <summary>
    /// Usa versione del padre (se attiva la gestione delle versioni)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string md_usaversp { get; set; } = null!;

    /// <summary>
    /// Cod. Posizione
    /// </summary>
    [StringLength(12)]
    [Unicode(false)]
    public string md_codposi { get; set; } = null!;

    [ForeignKey("md_codfigli, codditt")]
    [InverseProperty("movdis")]
    public virtual artico artico { get; set; } = null!;

    [ForeignKey("md_coddb, codditt")]
    [InverseProperty("movdis")]
    public virtual distba distba { get; set; } = null!;
}
