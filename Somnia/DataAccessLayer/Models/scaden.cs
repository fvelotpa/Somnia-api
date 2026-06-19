using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Scadenze ed effetti (attivi e passivi)
/// </summary>
[PrimaryKey("sc_conto", "sc_annpar", "sc_alfpar", "sc_numpar", "sc_integr", "sc_numrata", "codditt")]
[Table("scaden")]
[Index("codditt", "sc_codseco", "sc_conto", "sc_annpar", "sc_numpar", Name = "scaden_codseco")]
public partial class scaden
{
    /// <summary>
    /// cod ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice conto
    /// </summary>
    [Key]
    public int sc_conto { get; set; }

    /// <summary>
    /// Anno partita
    /// </summary>
    [Key]
    public short sc_annpar { get; set; }

    /// <summary>
    /// Serie partita
    /// </summary>
    [Key]
    [StringLength(3)]
    [Unicode(false)]
    public string sc_alfpar { get; set; } = null!;

    /// <summary>
    /// Numero partita
    /// </summary>
    [Key]
    public int sc_numpar { get; set; }

    /// <summary>
    /// Numero rata
    /// </summary>
    [Key]
    public short sc_numrata { get; set; }

    /// <summary>
    /// Data scadenza
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime sc_datsca { get; set; }

    /// <summary>
    /// Causale
    /// </summary>
    public short sc_causale { get; set; }

    /// <summary>
    /// Descrizione supplementare
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? sc_descr { get; set; }

    /// <summary>
    /// Attiva(D)/Passiva(A)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string sc_darave { get; set; } = null!;

    /// <summary>
    /// Importo (in negativo se in Avere)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal sc_importo { get; set; }

    /// <summary>
    /// Importo
    /// </summary>
    [Column(TypeName = "money")]
    public decimal sc_importoda { get; set; }

    /// <summary>
    /// Data documento
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? sc_datdoc { get; set; }

    /// <summary>
    /// Serie documento
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string sc_alfdoc { get; set; } = null!;

    /// <summary>
    /// Num. documento
    /// </summary>
    public int sc_numdoc { get; set; }

    /// <summary>
    /// Insoluto (S/N/O) O = rata originaria diventata insoluta
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string sc_insolu { get; set; } = null!;

    /// <summary>
    /// Cod. Pagamento
    /// </summary>
    public short sc_codpaga { get; set; }

    /// <summary>
    /// Tipo pagamento
    /// </summary>
    public short sc_tippaga { get; set; }

    /// <summary>
    /// Codice Ns. Banca per incasso/pagamento
    /// </summary>
    public short sc_codbanc { get; set; }

    /// <summary>
    /// Numero solleciti inviati
    /// </summary>
    public short sc_sollec { get; set; }

    /// <summary>
    /// Codice valuta
    /// </summary>
    public short sc_codvalu { get; set; }

    /// <summary>
    /// Importo in valuta (in negativo se in Avere)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal sc_impval { get; set; }

    /// <summary>
    /// Importo in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal sc_impvalda { get; set; }

    /// <summary>
    /// Codice agente
    /// </summary>
    public short sc_codcage { get; set; }

    /// <summary>
    /// Cod. Abi (Banca del cliente/fornitore)
    /// </summary>
    public int sc_abi { get; set; }

    /// <summary>
    /// Cod. Cab (Banca del cliente/Fornitore)
    /// </summary>
    public int sc_cab { get; set; }

    /// <summary>
    /// Num. conto corrente del cliente/Fornitore (3.a coord. bancaria)
    /// </summary>
    [StringLength(70)]
    [Unicode(false)]
    public string? sc_numcc { get; set; }

    /// <summary>
    /// Cod. Contropartita (cod. cliente  per RB in portafoglio)
    /// </summary>
    public int sc_controp { get; set; }

    /// <summary>
    /// Cambio
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal sc_cambio { get; set; }

    /// <summary>
    /// Importo documento di origine (tot. fattura)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal sc_impfat { get; set; }

    /// <summary>
    /// Da notula ? S=si, da notula, C=normale, cioè fattura o altro doc.
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? sc_salcon { get; set; }

    /// <summary>
    /// Nome banca del cliente/Fornitore
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? sc_banc1 { get; set; }

    /// <summary>
    /// Nome filiale banca del cliente/Fornitore
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? sc_banc2 { get; set; }

    /// <summary>
    /// Stampato (S/N) per le RB
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string sc_flsta { get; set; } = null!;

    /// <summary>
    /// Presentato (oppure autorizzato il pagamento) (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string sc_fldis { get; set; } = null!;

    /// <summary>
    /// Pagato/incassato (S/N) (scadenza aperta o chiusa)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string sc_flsaldato { get; set; } = null!;

    /// <summary>
    /// Data distinta presentazione o data autorizzaz.al pagamento
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? sc_dtdist { get; set; }

    /// <summary>
    /// Nome operatore che ha autorizz. a pagare/o ha emisso la distinta
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? sc_opdist { get; set; }

    /// <summary>
    /// Data registrazione incasso/pagamento
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? sc_dtsaldato { get; set; }

    /// <summary>
    /// Cod. destinazione effetto (se diverso)
    /// </summary>
    public int sc_coddest { get; set; }

    /// <summary>
    /// Importo bolli su effetto
    /// </summary>
    [Column(TypeName = "money")]
    public decimal sc_bolli { get; set; }

    /// <summary>
    /// Imposto spese insoluto (da addebitare al cliente)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal sc_speins { get; set; }

    /// <summary>
    /// Anno del n. effetto
    /// </summary>
    public short sc_anneff { get; set; }

    /// <summary>
    /// Num. effetto
    /// </summary>
    public int sc_numeff { get; set; }

    /// <summary>
    /// Anno distinta presentazione
    /// </summary>
    public short sc_anndist { get; set; }

    /// <summary>
    /// Num. distinta presentazione
    /// </summary>
    public int sc_numdist { get; set; }

    /// <summary>
    /// Data registraz. contabile dell&apos;emissione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? sc_datreg { get; set; }

    /// <summary>
    /// Num. registraz. contabile dell&apos;emissione
    /// </summary>
    public int sc_numreg { get; set; }

    /// <summary>
    /// Num registrazione incasso/pagamento
    /// </summary>
    public int sc_rgsaldato { get; set; }

    /// <summary>
    /// Reg. di pn integrativa
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string sc_integr { get; set; } = null!;

    /// <summary>
    /// Numero di protocollo iva acquisto
    /// </summary>
    public int sc_numprot { get; set; }

    /// <summary>
    /// Data ultimo aggiornamento
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime sc_ultagg { get; set; }

    /// <summary>
    /// Causale blocco (non usato)
    /// </summary>
    public short sc_caubloc { get; set; }

    /// <summary>
    /// Nome operatore
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string sc_opnome { get; set; } = null!;

    /// <summary>
    /// commessa
    /// </summary>
    public int sc_commeca { get; set; }

    /// <summary>
    /// sottocommessa
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string sc_subcommeca { get; set; } = null!;

    /// <summary>
    /// alfa (serie) protocollo
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string sc_alfpro { get; set; } = null!;

    /// <summary>
    /// genera nota accredito S/N (CH)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string sc_gennac { get; set; } = null!;

    /// <summary>
    /// importo abbuono,  con segno (positivo=abb.pass negat=abb.attivo) (CH)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal sc_impabb { get; set; }

    /// <summary>
    /// Causale valutaria (bonifici esteri)
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string? sc_cauval { get; set; }

    /// <summary>
    /// Tipo CSV (per bonifici esteri : blank, REG, EMI, INF, SNR)
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? sc_tipcvs { get; set; }

    /// <summary>
    /// Cin
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? sc_cin { get; set; }

    /// <summary>
    /// Prefisso IBAN (italia)
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string? sc_prefiban { get; set; }

    /// <summary>
    /// IBAN (estero)
    /// </summary>
    [StringLength(70)]
    [Unicode(false)]
    public string? sc_iban { get; set; }

    /// <summary>
    /// cod sottotipo pag &apos;da qui net 2012 / 17
    /// </summary>
    public short sc_codstpg { get; set; }

    /// <summary>
    /// Cod. nota autorizzativa
    /// </summary>
    public short sc_codnaut { get; set; }

    /// <summary>
    /// descr note per autorizzazione
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? sc_desnotaut { get; set; }

    /// <summary>
    /// Data prevista incasso/pagamento
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? sc_dtprevip { get; set; }

    /// <summary>
    /// Flag &apos;data prevista bloccata&apos; S=si , N=no=ricalcola
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string sc_fldatprbl { get; set; } = null!;

    /// <summary>
    /// num rata orig.  di rif  (nel record di insoluto lega la data di insoluto alla rata orginaria che lo ha generato)
    /// </summary>
    public short sc_numratarif { get; set; }

    /// <summary>
    /// Data scadenza originaria (serve per il calcolo  del tempo medio di ritardo inca/pagamento, dopo una ripianificazione della scadenza)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? sc_datscadorig { get; set; }

    /// <summary>
    /// collegamento a tabella INCDIFF per ABPD
    /// </summary>
    public int sc_codincdiff { get; set; }

    /// <summary>
    /// Chiave alternativa per identificare la scadenza
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? sc_key2 { get; set; }

    /// <summary>
    /// banca cod. BIC/SWIFT
    /// </summary>
    [StringLength(14)]
    [Unicode(false)]
    public string? sc_swift { get; set; }

    /// <summary>
    /// tipo scadenza RID &apos; &apos; = unica rata, &apos;P&apos; = prima rata, &apos;U&apos; = ultima rata, &apos;R&apos; = rata ne prima ne ultima 
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string sc_tiposeqrid { get; set; } = null!;

    /// <summary>
    /// tipo RID (&apos; &apos; = no RID,  C = SDD CORE (tutti i tipi di clienti/RID ORDINARIO), B = SDD B2B (solo per clienti di tipo &apos;BUSINESS&apos;/ RID VELOCE)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string sc_tiporid { get; set; } = null!;

    /// <summary>
    /// Data sottoscrizione mandato RID
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? sc_dtmandrid { get; set; }

    /// <summary>
    /// ID mandato RID
    /// </summary>
    [StringLength(35)]
    [Unicode(false)]
    public string? sc_idmandrid { get; set; }

    /// <summary>
    /// Codice CUP
    /// </summary>
    [StringLength(15)]
    [Unicode(false)]
    public string? sc_cup { get; set; }

    /// <summary>
    /// Codice CIG
    /// </summary>
    [StringLength(15)]
    [Unicode(false)]
    public string? sc_cig { get; set; }

    /// <summary>
    /// Riferimento ordine Pubblica amministrazione
    /// </summary>
    [StringLength(100)]
    [Unicode(false)]
    public string? sc_riferimpa { get; set; }

    /// <summary>
    /// Modalità di pagamento per fattura elettronica (scritto solo da BNVEPNFA). es &apos;MP05&apos;
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string sc_modpagafe { get; set; } = null!;

    /// <summary>
    /// S/N Scadenza di tipo ritenuta (modulo ritenute BNPE)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string sc_ritenuta { get; set; } = null!;

    /// <summary>
    /// Note part.
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? sc_notepart { get; set; }

    /// <summary>
    /// Partita 2
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? sc_partita2 { get; set; }

    /// <summary>
    /// così composta “CUP: &lt;idCup&gt;, CIG:&lt;idCig&gt;, CUP:&lt;idCup2&gt;, CIG:&lt;idCig2&gt;,
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? sc_altricigcup { get; set; }

    /// <summary>
    /// Codice sezionale contabile
    /// </summary>
    [StringLength(6)]
    [Unicode(false)]
    public string sc_codseco { get; set; } = null!;

    /// <summary>
    /// S/N scadenza anticipata (banca c/to anticipi su ft)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string sc_flant { get; set; } = null!;

    /// <summary>
    /// importo anticipato (banca c/to anticipi su ft)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal sc_importoant { get; set; }

    /// <summary>
    /// numero distinta  (banca c/to anticipi su ft)
    /// </summary>
    public int sc_numdistant { get; set; }

    /// <summary>
    /// anno distinta  (banca c/to anticipi su ft)
    /// </summary>
    public int sc_anndistant { get; set; }

    /// <summary>
    /// data distinta  (banca c/to anticipi su ft)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? sc_datdistant { get; set; }

    /// <summary>
    /// percentuale anticipata (banca c/to anticipi su ft)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal sc_percant { get; set; }

    /// <summary>
    /// cod banca c/to anticipi  (banca c/to anticipi su ft)
    /// </summary>
    public short sc_codbanc2 { get; set; }

    /// <summary>
    /// Forma di garanzia accessoria alla richiesta di anticipo  (banca c/to anticipi su ft)
    /// </summary>
    [Unicode(false)]
    public string? sc_formga { get; set; }

    /// <summary>
    /// Descrizione clausole contrattuali  (banca c/to anticipi su ft)
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? sc_caucont { get; set; }

    /// <summary>
    /// Richiamato
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string sc_flrich { get; set; } = null!;

    /// <summary>
    /// Importo da di origine
    /// </summary>
    [Column(TypeName = "money")]
    public decimal sc_importodaorig { get; set; }

    /// <summary>
    /// importo anticipato in valuta (banca c/to anticipi su ft)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal sc_importoantval { get; set; }

    /// <summary>
    /// Codice conto originario dal quale ho creato il c/anticipo
    /// </summary>
    public int sc_contoorig { get; set; }

    /// <summary>
    /// Cod. voce finanziaria
    /// </summary>
    [StringLength(6)]
    [Unicode(false)]
    public string? sc_codvfde { get; set; }

    /// <summary>
    /// Cod. voce finanziaria DSCR
    /// </summary>
    public short sc_coddcvd { get; set; }

    [ForeignKey("sc_conto, codditt")]
    [InverseProperty("scadens")]
    public virtual anagra anagra { get; set; } = null!;
}
