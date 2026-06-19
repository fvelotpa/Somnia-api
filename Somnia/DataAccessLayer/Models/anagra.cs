using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Anagrafica Clienti/fornitori/sottoconti
/// </summary>
[PrimaryKey("an_conto", "codditt")]
[Table("anagra")]
[Index("an_estpariva", Name = "anagra_ag_estpariva")]
public partial class anagra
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
    public int an_conto { get; set; }

    /// <summary>
    /// Tipo conto
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string an_tipo { get; set; } = null!;

    /// <summary>
    /// Rag.sociale/descrizione
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string an_descr1 { get; set; } = null!;

    /// <summary>
    /// Rag.sociale/descrione (2.a parte)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? an_descr2 { get; set; }

    /// <summary>
    /// Indirizzo
    /// </summary>
    [StringLength(70)]
    [Unicode(false)]
    public string? an_indir { get; set; }

    /// <summary>
    /// Cap
    /// </summary>
    [StringLength(10)]
    [Unicode(false)]
    public string? an_cap { get; set; }

    /// <summary>
    /// Citta&apos;/localita&apos;
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? an_citta { get; set; }

    /// <summary>
    /// Provincia
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string? an_prov { get; set; }

    /// <summary>
    /// Cod.Fiscale
    /// </summary>
    [StringLength(16)]
    [Unicode(false)]
    public string? an_codfis { get; set; }

    /// <summary>
    /// Partita Iva
    /// </summary>
    [StringLength(11)]
    [Unicode(false)]
    public string? an_pariva { get; set; }

    /// <summary>
    /// Cod. controp. abituale (o contr. ratei/risc per i sottoc; se an_pccontropr &lt;&gt; 0 è controp abituale risconti)
    /// </summary>
    public int an_controp { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string an_alleg { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string an_persf { get; set; } = null!;

    /// <summary>
    /// Gest.Partite
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string an_partite { get; set; } = null!;

    /// <summary>
    /// Num.telefono
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string? an_telef { get; set; }

    /// <summary>
    /// Num. fax
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string? an_faxtlx { get; set; }

    /// <summary>
    /// Contatto (persona)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? an_contatt { get; set; }

    /// <summary>
    /// Data ultimo aggiorn.
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? an_ultagg { get; set; }

    /// <summary>
    /// Cod. zona
    /// </summary>
    public short an_zona { get; set; }

    /// <summary>
    /// Cod. categoria
    /// </summary>
    public short an_categ { get; set; }

    /// <summary>
    /// Cod. esenzione Iva
    /// </summary>
    public short an_codese { get; set; }

    /// <summary>
    /// Cod. Pagamento
    /// </summary>
    public short an_codpag { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal an_scont1 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal an_scont2 { get; set; }

    /// <summary>
    /// Cod. Agente
    /// </summary>
    public short an_agente { get; set; }

    /// <summary>
    /// Banca appoggio (nome)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? an_banc1 { get; set; }

    /// <summary>
    /// Banca appoggio (filiale/sede)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? an_banc2 { get; set; }

    /// <summary>
    /// Cod. Abi banca d&apos;appoggio
    /// </summary>
    public int an_abi { get; set; }

    /// <summary>
    /// Cod. Cab banca d&apos;appoggio
    /// </summary>
    public int an_cab { get; set; }

    /// <summary>
    /// Num. conto corrente
    /// </summary>
    [StringLength(70)]
    [Unicode(false)]
    public string? an_rifriba { get; set; }

    /// <summary>
    /// Addebito spese incasso
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string an_spinc { get; set; } = null!;

    /// <summary>
    /// Addebito spese bolli
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string an_bolli { get; set; } = null!;

    /// <summary>
    /// Numero dich. d&apos;intenti
    /// </summary>
    [StringLength(16)]
    [Unicode(false)]
    public string? an_numdic { get; set; }

    /// <summary>
    /// Data dich. d&apos;intenti
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? an_datdic { get; set; }

    /// <summary>
    /// Listino applicato
    /// </summary>
    public short an_listino { get; set; }

    /// <summary>
    /// Addebito cauzioni
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string an_vuoti { get; set; } = null!;

    /// <summary>
    /// Cod. valuta
    /// </summary>
    public short an_valuta { get; set; }

    /// <summary>
    /// Classe provvigioni
    /// </summary>
    public short an_claprov { get; set; }

    /// <summary>
    /// Classe sconto
    /// </summary>
    public short an_clascon { get; set; }

    /// <summary>
    /// Note
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? an_note { get; set; }

    /// <summary>
    /// Cod. porto
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? an_porto { get; set; }

    /// <summary>
    /// Cod. Vettore
    /// </summary>
    public short an_vett { get; set; }

    /// <summary>
    /// Tipo fatturazione R=ripilogativa A=accomp. B=per bolla D=per destin.)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string an_fatt { get; set; } = null!;

    /// <summary>
    /// Fido (mil lire o euro)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal an_fido { get; set; }

    /// <summary>
    /// Cod. destinazione merce
    /// </summary>
    public int an_destin { get; set; }

    /// <summary>
    /// Gestione Scadenziario
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string an_scaden { get; set; } = null!;

    /// <summary>
    /// Data acquisizione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? an_dtaper { get; set; }

    [StringLength(7)]
    [Unicode(false)]
    public string? an_dummy { get; set; }

    /// <summary>
    /// Stato
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? an_stato { get; set; }

    /// <summary>
    /// Cod. 2.o agente
    /// </summary>
    public short an_agente2 { get; set; }

    /// <summary>
    /// Rif. Piano conti Cee (2)
    /// </summary>
    [StringLength(8)]
    [Unicode(false)]
    public string? an_kpccee2 { get; set; }

    /// <summary>
    /// Rif. Piano conti Cee (1)
    /// </summary>
    [StringLength(8)]
    [Unicode(false)]
    public string? an_kpccee { get; set; }

    /// <summary>
    /// Collegam. con PianoConti di  Contab. analitica ( blank=no, 1= si)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string an_flci { get; set; } = null!;

    [StringLength(3)]
    [Unicode(false)]
    public string? an_unmis { get; set; }

    /// <summary>
    /// Accettazione data/periodo compet.
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string an_accperi { get; set; } = null!;

    /// <summary>
    /// Codice Mastro di CG
    /// </summary>
    public int an_codmast { get; set; }

    /// <summary>
    /// Note conto
    /// </summary>
    [Unicode(false)]
    public string? an_note2 { get; set; }

    /// <summary>
    /// Tipo blocco del conto (F=fido, I0insoluti N=no, R=rim.dir.scad. B=blocco fisso)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string an_blocco { get; set; } = null!;

    /// <summary>
    /// Giorno della settimana consegna
    /// </summary>
    public short an_gcons { get; set; }

    /// <summary>
    /// Indirizzo posta elettronica
    /// </summary>
    [StringLength(100)]
    [Unicode(false)]
    public string? an_email { get; set; }

    /// <summary>
    /// Indirizzo Web Server
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? an_website { get; set; }

    /// <summary>
    /// Rif. Piano conti riclassificato dare
    /// </summary>
    [StringLength(8)]
    [Unicode(false)]
    public string? an_rifricd { get; set; }

    /// <summary>
    /// Rif. Piano conti riclassificato avere
    /// </summary>
    [StringLength(8)]
    [Unicode(false)]
    public string? an_rifrica { get; set; }

    /// <summary>
    /// Tipo di trasmiss. messaggi preferita (S=e-mail, N=fax, W=winfax)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string an_usaem { get; set; } = null!;

    /// <summary>
    /// Cod. Lingua
    /// </summary>
    public short an_codling { get; set; }

    /// <summary>
    /// Rating di affidamento
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? an_rating { get; set; }

    /// <summary>
    /// Cod. ns. banca
    /// </summary>
    public short an_codbanc { get; set; }

    /// <summary>
    /// Aggiunta a cod. controp. articolo
    /// </summary>
    public short an_agcontrop { get; set; }

    /// <summary>
    /// Conc. aut. privacy
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string an_privacy { get; set; } = null!;

    /// <summary>
    /// Cod. Nat. trans.
    /// </summary>
    public short an_codntra { get; set; }

    /// <summary>
    /// Status (attivo, inattivo, potenziale)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string an_status { get; set; } = null!;

    /// <summary>
    /// Cod.canale di vendita
    /// </summary>
    public short an_codcana { get; set; }

    /// <summary>
    /// Cod. tipo bolla/fattura
    /// </summary>
    public short an_codtpbf { get; set; }

    /// <summary>
    /// Periodo di fatturazione (blank=qualsiasi, mensile, settimanale, quindicinale, giornaliero)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string an_perfatt { get; set; } = null!;

    /// <summary>
    /// Cod. conto fatturazione
    /// </summary>
    public int an_contfatt { get; set; }

    /// <summary>
    /// Cod. nostro presso di loro
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? an_codnscol { get; set; }

    /// <summary>
    /// Mese escluso 1
    /// </summary>
    public short an_mesees1 { get; set; }

    /// <summary>
    /// Mese escluso 2
    /// </summary>
    public short an_mesees2 { get; set; }

    /// <summary>
    /// Giorno fisso pagamento
    /// </summary>
    public short an_giofiss { get; set; }

    /// <summary>
    /// cod. dest. pagamenti
    /// </summary>
    public int an_destpag { get; set; }

    /// <summary>
    /// Cod. 2.o Vettore
    /// </summary>
    public short an_vett2 { get; set; }

    /// <summary>
    /// Numero dich. d&apos;intenti prot.
    /// </summary>
    [StringLength(16)]
    [Unicode(false)]
    public string? an_numdicp { get; set; }

    /// <summary>
    /// Data dich. d&apos;intenti prot.
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? an_datdicp { get; set; }

    /// <summary>
    /// Scadenza dich. intenti
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? an_scaddic { get; set; }

    /// <summary>
    /// Importo massimo dich. intenti
    /// </summary>
    [Column(TypeName = "money")]
    public decimal an_maxdic { get; set; }

    /// <summary>
    /// Nome op. ultima modifica
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? an_opnome { get; set; }

    /// <summary>
    /// tipo get. conai N=no S=si, E=esenzione
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string an_gescon { get; set; } = null!;

    /// <summary>
    /// % esenz. conai
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal an_perescon { get; set; }

    /// <summary>
    /// userid per sito web
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? an_webuid { get; set; }

    /// <summary>
    /// password per sito web
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? an_webpwd { get; set; }

    /// <summary>
    /// cod. anagraf. generale
    /// </summary>
    public int an_codanag { get; set; }

    /// <summary>
    /// cod. p.dei conti
    /// </summary>
    [StringLength(12)]
    [Unicode(false)]
    public string an_codpcon { get; set; } = null!;

    /// <summary>
    /// cod. conto in p.dei conti
    /// </summary>
    public int an_pcconto { get; set; }

    /// <summary>
    /// Tipo soggetto : persona Fisica o Giuridica
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string an_persfg { get; set; } = null!;

    /// <summary>
    /// Professionista (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string an_profes { get; set; } = null!;

    /// <summary>
    /// Condominio (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string an_condom { get; set; } = null!;

    /// <summary>
    /// Tipo sogg. iva (Normale, escL. da Iva11, Intracee, Extracee, Rsm, Dogana)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string an_tpsogiva { get; set; } = null!;

    /// <summary>
    /// Cod. comune
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string? an_codcomu { get; set; }

    /// <summary>
    /// cod. indir. per corrispondenza (se div. da sede ammin.)
    /// </summary>
    public int an_destcorr { get; set; }

    /// <summary>
    /// cod. indir. sede legale (solo P.Giur., e solo se &lt;&gt; sede ammin.)
    /// </summary>
    public int an_destsedel { get; set; }

    /// <summary>
    /// cod. indir. per dom. fiscale (solo se &lt;&gt; sede ammin.)
    /// </summary>
    public int an_destdomf { get; set; }

    /// <summary>
    /// cod. indir. residenza anagrafica (solo P.fis. e solo se &lt;&gt; sede ammin.)
    /// </summary>
    public int an_destresan { get; set; }

    /// <summary>
    /// Sigla ricerca
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? an_siglaric { get; set; }

    /// <summary>
    /// Cognome distinto (solo PF)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? an_cognome { get; set; }

    /// <summary>
    /// Nome distinto (solo PF)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? an_nome { get; set; }

    /// <summary>
    /// Cod. comune di nascita
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string? an_codcomn { get; set; }

    /// <summary>
    /// nazionalità 1 (cod. di nazionalità)
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? an_nazion1 { get; set; }

    /// <summary>
    /// nazionalità 2
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? an_nazion2 { get; set; }

    /// <summary>
    /// telefono cellulare
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string? an_cell { get; set; }

    /// <summary>
    /// Titolo (es: Ing.)
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? an_titolo { get; set; }

    /// <summary>
    /// stato federato/contea
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? an_statofed { get; set; }

    /// <summary>
    /// conto funzionamento
    /// </summary>
    public int an_funzion { get; set; }

    /// <summary>
    /// sesso (Maschio, Femmina, S=Persona giuridica)  (percipienti)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string an_sesso { get; set; } = null!;

    /// <summary>
    /// data nascita  (percipienti)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? an_datnasc { get; set; }

    /// <summary>
    /// Città di nascita  (percipienti)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? an_citnasc { get; set; }

    /// <summary>
    /// Provincia di nascita  (percipienti)
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string? an_pronasc { get; set; }

    /// <summary>
    /// Stato di nascita  (percipienti)
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? an_stanasc { get; set; }

    /// <summary>
    /// cod. identificativo fiscale estero  (percipienti)
    /// </summary>
    [StringLength(28)]
    [Unicode(false)]
    public string? an_codfisest { get; set; }

    /// <summary>
    /// Tipo compenso abituale (tabrtac)
    /// </summary>
    public short an_codrtac { get; set; }

    /// <summary>
    /// Tipo acquisto per quadro A dell&apos;Iva 11 (era : &apos;N&apos; non definito &apos;R&apos; =beni dest riv  &apos;S&apos;=beni strum  &apos;L&apos; =leasing A = altro )
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string an_tipacq { get; set; } = null!;

    /// <summary>
    /// Test segno : 0=non controlla, 1=dare 2=avere
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string an_cksegno { get; set; } = null!;

    /// <summary>
    /// Imprese miste : 0=non interessa 1=altre attività 2=servizi
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string an_conprof { get; set; } = null!;

    /// <summary>
    /// cod. totalizzatore per registro cronologico (tabella genesys)(0=non int) (15=non total. 16=cassa/banca)
    /// </summary>
    public short an_totcron { get; set; }

    /// <summary>
    /// Controlla semplificata (0=non int. 1=non valida 2=si valida 3=valida ma non stampare su registro iva)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string an_contrsemp { get; set; } = null!;

    /// <summary>
    /// Manutenzionie riparaz. (0=non int.; 1=interessa +;  2=interessa - )
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string an_manrip { get; set; } = null!;

    /// <summary>
    /// % manut. riparazione (es. 5% oppure diversa)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal an_percman { get; set; }

    /// <summary>
    /// Colonna in stampa bilancio a sez. contrapp. (0=non interessa, 1=sez. opposta -; 2=dare; 3=avere)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string an_colbil { get; set; } = null!;

    /// <summary>
    /// Voce Irap (0=non itenressa, else tabella genesys)
    /// </summary>
    public short an_voceirap { get; set; }

    /// <summary>
    /// Tipo variaz. Irap (0=non interessa, 1=in aumento-; 2=in diminuz.)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string an_varirap { get; set; } = null!;

    /// <summary>
    /// % variaz. Irap (se 0= 100%)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal an_pervari { get; set; }

    /// <summary>
    /// calcolo costo venduto (0=non int. 1=acq. merci 1.a 2=acq.merci 2.a 3=rim.in.1.a 4=rim.in.2.a 5=ricavi 1.a 6=ricavi 2.a)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string an_cosvend { get; set; } = null!;

    /// <summary>
    /// % inded. Imposte dirette
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal an_indiidd { get; set; }

    /// <summary>
    /// Az. di comodo (vedi tabella genesys) 0=non int.
    /// </summary>
    public short an_azcom { get; set; }

    /// <summary>
    /// Interessa Ricavometro imprese 1=si  0=non int.
    /// </summary>
    public short an_ricmimp { get; set; }

    /// <summary>
    /// Interessa Ricavometro professionisti 1=si 0=non int.
    /// </summary>
    public short an_ricmpro { get; set; }

    /// <summary>
    /// Interessa Studi settore imprese 1=si 0=non int. 2=punto/att, 3=studi e punto/att.
    /// </summary>
    public short an_stseimp { get; set; }

    /// <summary>
    /// Interessa Studi settore professionisti 1=si  0=non int. 2=punto/att, 3=studi e punto/att.
    /// </summary>
    public short an_stsepro { get; set; }

    /// <summary>
    /// Soggetto  residente S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string an_soggresi { get; set; } = null!;

    /// <summary>
    /// Omocodice S/N (se S non controlla cod. fiscale)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string an_omocodice { get; set; } = null!;

    /// <summary>
    /// Soggetto NR : codice stato estero (x cod.ISO)
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? an_estcodiso { get; set; }

    /// <summary>
    ///                      numero identificativo IVA stato estero
    /// </summary>
    [StringLength(28)]
    [Unicode(false)]
    public string? an_estpariva { get; set; }

    /// <summary>
    /// Collegato al conto costi/ricavi sospesi (proessionisti)? : N=no S=si
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string an_sosppr { get; set; } = null!;

    /// <summary>
    /// IBAN (estero)
    /// </summary>
    [StringLength(70)]
    [Unicode(false)]
    public string? an_iban { get; set; }

    /// <summary>
    /// Gestione Intragruppo S/N/... (non utilizzato)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string an_intragr { get; set; } = null!;

    /// <summary>
    /// % inded. IRAP
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal an_indirap { get; set; }

    /// <summary>
    /// % inded. Imposte dirette per sit. economiche patrim.
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal an_indiiddsit { get; set; }

    /// <summary>
    /// data inizio validità
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime an_datini { get; set; }

    /// <summary>
    /// data inizio validità
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime an_datfin { get; set; }

    /// <summary>
    /// opzioni per conto di gestione (solo se conto funz. &lt;&gt;0) (S=prendi il campo dal conto di funz.) 1=tipi di ricl. 2=irap 3=iirr 4=ricavom. 5=studi di sett 6=az. comodo 7=riclas.tabellari
    /// </summary>
    [StringLength(14)]
    [Unicode(false)]
    public string an_opzgest { get; set; } = null!;

    /// <summary>
    /// campo libero stringa
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? an_libstr1 { get; set; }

    /// <summary>
    /// campo libero intero
    /// </summary>
    public short an_libint1 { get; set; }

    /// <summary>
    /// Cod. Pagamento inf. alla soglia
    /// </summary>
    public short an_codpaga2 { get; set; }

    /// <summary>
    /// Cin
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? an_cin { get; set; }

    /// <summary>
    /// Prefisso IBAN (italia)
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string? an_prefiban { get; set; }

    /// <summary>
    /// Cod. dimensione ca (solo clienti, e solo se gestito in analitica DC quella dimensione K)
    /// </summary>
    [StringLength(12)]
    [Unicode(false)]
    public string an_coddica { get; set; } = null!;

    /// <summary>
    /// valore dimensione (solo clienti, e solo se gestito in analitica DC quella dimensione K)
    /// </summary>
    [StringLength(12)]
    [Unicode(false)]
    public string an_coddicv { get; set; } = null!;

    /// <summary>
    /// Cod. tipologia centro di costo/ecc (per l&apos;applic. degli schemi) (solo clienti, e solo se gestito in analitica DC quella dimensione K)
    /// </summary>
    public short an_codtcdc { get; set; }

    /// <summary>
    /// Cliente privato
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string an_privato { get; set; } = null!;

    /// <summary>
    /// Rating (nuova tesoreria) (es. &apos;4&apos; ) 1=inderogabile 2 = certo 3 =incerto 4 = inattendibile ,  blank non gestito
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string an_trating { get; set; } = null!;

    /// <summary>
    /// Cod. voce finanziaria (sul debito credito, non sul costo/ricavo)
    /// </summary>
    [StringLength(6)]
    [Unicode(false)]
    public string? an_codvfde { get; set; }

    /// <summary>
    /// Data ultima richiesta dati anagrafici cliente
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? an_dtricdati { get; set; }

    /// <summary>
    /// Se N la descrizione del sottoconto è libera, anche se il sottoconto è collegato ad un sottoconto PDC (non è un sottoconto ditta)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string an_fldespdc { get; set; } = null!;

    /// <summary>
    /// Coordinate geografiche - latitudine (coordinate tipo googlemaps)
    /// </summary>
    [StringLength(15)]
    [Unicode(false)]
    public string? an_latitud { get; set; }

    /// <summary>
    /// Coordinate geografiche - longitudine (coordinate tipo googlemaps)
    /// </summary>
    [StringLength(15)]
    [Unicode(false)]
    public string? an_longitud { get; set; }

    /// <summary>
    /// Il sottoconto può ricevere il ribaltamento di IVA inded in registraz. ft acq. S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string an_ivainded { get; set; } = null!;

    /// <summary>
    /// banca cod. BIC/SWIFT
    /// </summary>
    [StringLength(14)]
    [Unicode(false)]
    public string? an_swift { get; set; }

    /// <summary>
    /// tipo RID (&apos; &apos; = no RID,  C = SDD CORE (tutti i tipi di clienti/RID ORDINARIO), B = SDD B2B (solo per clienti di tipo &apos;BUSINESS&apos;/ RID VELOCE)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string an_tiporid { get; set; } = null!;

    /// <summary>
    /// Data sottoscrizione mandato RID
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? an_dtmandrid { get; set; }

    /// <summary>
    /// ID mandato RID
    /// </summary>
    [StringLength(35)]
    [Unicode(false)]
    public string? an_idmandrid { get; set; }

    /// <summary>
    /// Visibile da modulo collegamento e-commerce (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string an_webvis { get; set; } = null!;

    /// <summary>
    /// Codice ufficio pubblica amministrazione (per fattura elettronica)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? an_coduffpa { get; set; }

    /// <summary>
    /// Cod. Pagamento sup. alla soglia
    /// </summary>
    public short an_codpaga3 { get; set; }

    /// <summary>
    /// Importo sotto al quale utilizzare an_codpaga2 al posto di an_codpaga
    /// </summary>
    [Column(TypeName = "money")]
    public decimal an_codpagscagl1 { get; set; }

    /// <summary>
    /// Importo sopra al quale utilizzare an_codpaga3 al posto di an_codpaga
    /// </summary>
    [Column(TypeName = "money")]
    public decimal an_codpagscagl2 { get; set; }

    /// <summary>
    /// Trasporto A cura di (X = eredita)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string an_acuradi { get; set; } = null!;

    /// <summary>
    /// intrastat Servizi:paese di pagamento
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string? an_paepag { get; set; }

    /// <summary>
    /// Cod. Pagamento per prodotti deteriorabili
    /// </summary>
    public short an_codpagadet { get; set; }

    /// <summary>
    /// Cod. Pagamento inf. alla soglia per prodotti deteriorabili
    /// </summary>
    public short an_codpagadet2 { get; set; }

    /// <summary>
    /// Cod. Pagamento sup. alla soglia per prodotto deteriorabili
    /// </summary>
    public short an_codpagadet3 { get; set; }

    /// <summary>
    /// ECommerce: codice cliente da app. esterna
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? an_contoweb { get; set; }

    /// <summary>
    /// ECommerce: versione cliente da app. esterna
    /// </summary>
    public int an_versweb { get; set; }

    /// <summary>
    /// Indirizzo posta elettronica certificata
    /// </summary>
    [StringLength(100)]
    [Unicode(false)]
    public string? an_emailpec { get; set; }

    /// <summary>
    /// Codice EORI
    /// </summary>
    [StringLength(17)]
    [Unicode(false)]
    public string? an_codeori { get; set; }

    /// <summary>
    /// Escluso da gestione fattura elettronica (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string an_ckfe { get; set; } = null!;

    /// <summary>
    /// Codice esenzione CONAI
    /// </summary>
    public short an_codtecn { get; set; }

    /// <summary>
    /// Escluso dalla fatturazione elettronica
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string an_feescl { get; set; } = null!;

    /// <summary>
    /// Formato per numero documento esteso fattura elettronica (doc. ricevuti)
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? an_fenumdoc { get; set; }

    /// <summary>
    /// Formato per id documento nei dati ddt fatture elettroniche (doc. ricevuti)
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? an_fenumddt { get; set; }

    /// <summary>
    /// Indirizzo posta elettronica SDI
    /// </summary>
    [StringLength(100)]
    [Unicode(false)]
    public string? an_emailsdi { get; set; }

    /// <summary>
    /// Partita Iva del gruppo IVA
    /// </summary>
    [StringLength(11)]
    [Unicode(false)]
    public string? an_parivagi { get; set; }

    /// <summary>
    /// Codice conto che identifica il gruppo IVA (per Fatt. elettr.)
    /// </summary>
    public int an_contogi { get; set; }

    /// <summary>
    /// prot. invio telematico
    /// </summary>
    [StringLength(23)]
    [Unicode(false)]
    public string? an_diprottel { get; set; }

    /// <summary>
    /// Autorizzazione privacy 2
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string an_privacy2 { get; set; } = null!;

    /// <summary>
    /// Autorizzazione privacy 3
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string an_privacy3 { get; set; } = null!;

    /// <summary>
    /// Autorizzazione privacy 4
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string an_privacy4 { get; set; } = null!;

    /// <summary>
    /// Autorizzazione privacy 5
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string an_privacy5 { get; set; } = null!;

    /// <summary>
    /// Autorizzazione privacy 6
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string an_privacy6 { get; set; } = null!;

    /// <summary>
    /// Data scadenza privacy
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? an_privacyscad { get; set; }

    /// <summary>
    /// Data scadenza privacy
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? an_privacy2scad { get; set; }

    /// <summary>
    /// Data scadenza privacy
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? an_privacy3scad { get; set; }

    /// <summary>
    /// Data scadenza privacy
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? an_privacy4scad { get; set; }

    /// <summary>
    /// Data scadenza privacy
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? an_privacy5scad { get; set; }

    /// <summary>
    /// Data scadenza privacy
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? an_privacy6scad { get; set; }

    /// <summary>
    /// Codice lotteria scontrini
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? an_lotteria { get; set; }

    /// <summary>
    /// Codice Classificazione clienti\fornitori 1
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string an_codcla1 { get; set; } = null!;

    /// <summary>
    /// Codice Classificazione clienti\fornitori 2
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string an_codcla2 { get; set; } = null!;

    /// <summary>
    /// Codice Classificazione clienti\fornitori 3
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string an_codcla3 { get; set; } = null!;

    /// <summary>
    /// Codice Classificazione clienti\fornitori 4
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string an_codcla4 { get; set; } = null!;

    /// <summary>
    /// Codice Classificazione clienti\fornitori 5
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string an_codcla5 { get; set; } = null!;

    /// <summary>
    /// Cod. 3.o agente
    /// </summary>
    public short an_agente3 { get; set; }

    /// <summary>
    /// Cod. 4.o agente
    /// </summary>
    public short an_agente4 { get; set; }

    /// <summary>
    /// Cod. 5.o agente
    /// </summary>
    public short an_agente5 { get; set; }

    /// <summary>
    /// codice di tabnote per piede ordini
    /// </summary>
    public int an_codnotaor { get; set; }

    /// <summary>
    /// codice di tabnote per piede documenti di magazzino di consegna
    /// </summary>
    public int an_codnotacons { get; set; }

    /// <summary>
    /// codice di tabnote per piede documenti fatture immediate/differite
    /// </summary>
    public int an_codnotafat { get; set; }

    /// <summary>
    /// Cognome legale rappresentante
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? an_cognomerapp { get; set; }

    /// <summary>
    /// Nome legale rappresentante
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? an_nomerapp { get; set; }

    /// <summary>
    /// Codice Fiscale legale rappresentante
    /// </summary>
    [StringLength(16)]
    [Unicode(false)]
    public string? an_codfisrapp { get; set; }

    /// <summary>
    /// pwd per accesso a bus con codice cliente (tipo BtoB)
    /// </summary>
    [StringLength(25)]
    [Unicode(false)]
    public string? an_pwdlogin { get; set; }

    /// <summary>
    /// il cliente può loggarsi in bus (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string an_login { get; set; } = null!;

    /// <summary>
    /// Stampa prezzi su Offerte
    /// </summary>
    public int an_przstpoff { get; set; }

    /// <summary>
    /// Stampa prezzi su Preventivi
    /// </summary>
    public int an_przstpprev { get; set; }

    /// <summary>
    /// Stampa prezzi su Impegni Cliente
    /// </summary>
    public int an_przstpimp { get; set; }

    /// <summary>
    /// Stampa prezzi su DDT Emessi
    /// </summary>
    public int an_przstpddte { get; set; }

    /// <summary>
    /// Tipo stampa prezzi su Offerte
    /// </summary>
    public int an_tipoprzstpoff { get; set; }

    /// <summary>
    /// Tipo stampa prezzi su Preventivi
    /// </summary>
    public int an_tipoprzstpprev { get; set; }

    /// <summary>
    /// Tipo stampa prezzi su Impegni Clienti
    /// </summary>
    public int an_tipoprzstpimp { get; set; }

    /// <summary>
    /// Tipo stampa prezzi su DDT Emessi
    /// </summary>
    public int an_tipoprzstpddte { get; set; }

    /// <summary>
    /// Da monitorare in contabilità (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string an_criticocg { get; set; } = null!;

    /// <summary>
    /// S/N cliente con vendite su cui applicare il regime di reverse charge
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string an_clirevc { get; set; } = null!;

    /// <summary>
    /// Turno di chiusura
    /// </summary>
    [StringLength(15)]
    [Unicode(false)]
    public string? an_turno { get; set; }

    /// <summary>
    /// Classe di rischio PayLine CERVED: -1 = mai elaborato da cerved, 0 = da approfondire, 1 = non affidabile, 2 = cautela, 3 = no negatività, 4 = affidabile, 5 = no monitoraggio, 6 = non operativa, 7 = negatività gravi, 8 = negatività lievi, 10 n.a.
    /// </summary>
    public short an_clcerved { get; set; }

    /// <summary>
    /// Regime fiscale cedente/prestatore (FE estrazione documenti ricevuti) 1.2.1.8 &lt;RegimeFiscale&gt; 
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string? an_ceregfis { get; set; }

    /// <summary>
    /// Ufficio REA cedente/prestatore (FE estrazione documenti ricevuti) 1.2.4.1   &lt;Ufficio&gt;  &lt;IscrizioneREA&gt;
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string? an_cereauff { get; set; }

    /// <summary>
    /// Numero iscrizione REA cedente/prestatore (FE estrazione documenti ricevuti) 1.2.4.2   &lt;NumeroREA&gt; &lt;IscrizioneREA&gt;
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? an_cereanum { get; set; }

    /// <summary>
    /// Capitale sociale cedente/prestatore (FE estrazione documenti ricevuti) 1.2.4.3   &lt;CapitaleSociale&gt; &lt;IscrizioneREA&gt;
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? an_cereacapsoc { get; set; }

    /// <summary>
    /// Socio unico cedente/prestatore (FE estrazione documenti ricevuti) 1.2.4.4   &lt;SocioUnico&gt; &lt;IscrizioneREA&gt;
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string? an_cereasocioun { get; set; }

    /// <summary>
    /// Stato liquidazione cedente/prestatore (FE estrazione documenti ricevuti) 1.2.4.5   &lt;StatoLiquidazione&gt; &lt;IscrizioneREA&gt; 
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string? an_cereastatoliq { get; set; }

    /// <summary>
    /// Data costituzione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? an_datacost { get; set; }

    /// <summary>
    /// Stato attività
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string an_statoatt { get; set; } = null!;

    /// <summary>
    /// Utilizza il rappresentante fiscale (Fatt. eletrtonica)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string an_usarf { get; set; } = null!;

    /// <summary>
    /// Codice appalto, gestito in tabappa
    /// </summary>
    public int? an_codappa { get; set; }

    /// <summary>
    /// Numero dipendenti
    /// </summary>
    public int an_numdip { get; set; }

    /// <summary>
    /// Data inizio attività
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? an_dtiniatt { get; set; }

    /// <summary>
    /// Data cessazione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? an_dtcessaz { get; set; }

    /// <summary>
    /// Data/ora ultimo aggiornamento da Cribis
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? an_cbultagg { get; set; }

    /// <summary>
    /// Cod. Attività ATECO
    /// </summary>
    [StringLength(6)]
    [Unicode(false)]
    public string? an_codatec { get; set; }

    /// <summary>
    /// Descr. attività ATECO
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? an_desatec { get; set; }

    /// <summary>
    /// Calendario operativo per fornitori (drop shipping)
    /// </summary>
    public short an_codcal { get; set; }

    /// <summary>
    /// Cod. controp. abituale ratei
    /// </summary>
    public int an_contropr { get; set; }

    /// <summary>
    /// TIpo controllo fido su ordini
    /// </summary>
    public short an_fidoord { get; set; }

    /// <summary>
    /// Tipo controllo fido su ddt/fatture emesse
    /// </summary>
    public short an_fidodoc { get; set; }

    /// <summary>
    /// Cod. voce finanziaria DSCR
    /// </summary>
    public short an_coddcvd { get; set; }

    /// <summary>
    /// ID Protocollo dichiarazione nautica
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? an_nautprot { get; set; }

    /// <summary>
    /// Data dichiarazione nautica
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? an_nautdata { get; set; }

    [InverseProperty("anagra")]
    public virtual ICollection<anatric> anatrics { get; set; } = new List<anatric>();

    [InverseProperty("anagra")]
    public virtual ICollection<prinot> prinots { get; set; } = new List<prinot>();

    [InverseProperty("anagra")]
    public virtual ICollection<scaden> scadens { get; set; } = new List<scaden>();
}
