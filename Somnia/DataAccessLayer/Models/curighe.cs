using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Certificazione unica 770
/// </summary>
[PrimaryKey("codditt", "cu_idelab", "cu_riga")]
[Table("curighe")]
public partial class curighe
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// N° elaborazione
    /// </summary>
    [Key]
    public int cu_idelab { get; set; }

    /// <summary>
    /// N° riga
    /// </summary>
    [Key]
    public int cu_riga { get; set; }

    /// <summary>
    /// Riga inserita a mano
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string cu_insmanuale { get; set; } = null!;

    /// <summary>
    /// Data creazione elaborazione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime cu_dataelab { get; set; }

    /// <summary>
    /// Descrizione
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? cu_descriz { get; set; }

    /// <summary>
    /// Anno di riferimento
    /// </summary>
    public short cu_anno { get; set; }

    /// <summary>
    /// tipo fornitore del file rk A
    /// </summary>
    public short cu_atipforn { get; set; }

    /// <summary>
    /// Codice Fiscale fornitore del file Rk A
    /// </summary>
    [StringLength(16)]
    [Unicode(false)]
    public string? cu_acodfisforn { get; set; }

    /// <summary>
    /// Codice Fiscale sostituto d&apos;imposta
    /// </summary>
    [StringLength(16)]
    [Unicode(false)]
    public string? cu_bcodfis { get; set; }

    /// <summary>
    /// progressivo modulo record tipo &apos;B&apos;
    /// </summary>
    public int cu_bprogr { get; set; }

    /// <summary>
    /// Codice Fiscale produttore software
    /// </summary>
    [StringLength(16)]
    [Unicode(false)]
    public string? cu_bcodfissw { get; set; }

    /// <summary>
    /// Codice Fiscale intestazione stampa quadro B
    /// </summary>
    [StringLength(16)]
    [Unicode(false)]
    public string? cu_bcodfisst { get; set; }

    /// <summary>
    /// Comunicazione di annullamento (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string cu_bannull { get; set; } = null!;

    /// <summary>
    /// Comunicazione di rettifica (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string cu_bsostit { get; set; } = null!;

    /// <summary>
    /// Cognome  sostituto d&apos;imposta rk &quot;B&quot;
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? cu_bcognome { get; set; }

    /// <summary>
    /// Nome sostituto d&apos;imposta rk &quot;B&quot;
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? cu_bnome { get; set; }

    /// <summary>
    /// Denominazione sostituto d&apos;imposta rk &quot;B&quot;
    /// </summary>
    [StringLength(60)]
    [Unicode(false)]
    public string? cu_bdenom { get; set; }

    /// <summary>
    /// Indirizzo mail sostituto d&apos;imposta rk &quot;B&quot;
    /// </summary>
    [StringLength(100)]
    [Unicode(false)]
    public string? cu_bemail { get; set; }

    /// <summary>
    /// Telefono sostituto d&apos;imposta rk &quot;B&quot;
    /// </summary>
    [StringLength(12)]
    [Unicode(false)]
    public string? cu_btel { get; set; }

    /// <summary>
    /// Codice Fiscale del soggetto che effettua la comunicazione rk B
    /// </summary>
    [StringLength(16)]
    [Unicode(false)]
    public string? cu_bcodfisappr { get; set; }

    /// <summary>
    /// Codice carica del soggetto che effettua la comunicazione rk B
    /// </summary>
    public int cu_bcodcarrappr { get; set; }

    /// <summary>
    /// Cognome del soggetto che effettua la comunicazione rk B
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? cu_bcognrappr { get; set; }

    /// <summary>
    /// Nome del soggetto che effettua la comunicazione rk B
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? cu_bnomerappr { get; set; }

    /// <summary>
    /// Codice Fiscale società o ente dichiarante rk B
    /// </summary>
    [StringLength(16)]
    [Unicode(false)]
    public string? cu_bcodfisentedich { get; set; }

    /// <summary>
    /// firma comunicazione rk B
    /// </summary>
    public short cu_bfirma { get; set; }

    /// <summary>
    /// Codice Fiscale intermediario rk B
    /// </summary>
    [StringLength(16)]
    [Unicode(false)]
    public string? cu_bcodfisinter { get; set; }

    /// <summary>
    /// Impegno a trasferire in via telematica la comunicazione rk B
    /// </summary>
    public short cu_bimpinter { get; set; }

    /// <summary>
    /// data impegno a trasferire in via telematica la comunicazione rk B
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? cu_bdatimp { get; set; }

    /// <summary>
    /// firma intermediario rk B
    /// </summary>
    public short? cu_bfirmaimp { get; set; }

    /// <summary>
    /// progressivo certificazione rk D
    /// </summary>
    public int cu_dprogr { get; set; }

    /// <summary>
    /// ID invio assegnato dal servizio telematico che si intente sostituire rk D
    /// </summary>
    [StringLength(17)]
    [Unicode(false)]
    public string? cu_didinviosost { get; set; }

    /// <summary>
    /// Protocollo assegnato dal servizio telematico che si intente sostituire rk D
    /// </summary>
    public int cu_dprotsost { get; set; }

    /// <summary>
    /// A = annullamento singola CU, S = sostituzione singola CU rk D
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? cu_dtiposost { get; set; }

    /// <summary>
    /// flag conferma singola certificazione per controlli di corrispondenza rk D
    /// </summary>
    public short cu_dflag { get; set; }

    /// <summary>
    /// Codice Fiscale percipiente rk D
    /// </summary>
    [StringLength(16)]
    [Unicode(false)]
    public string? cu_dcodfis { get; set; }

    /// <summary>
    /// Cognome  sostituto d&apos;imposta rk &quot;D&quot;
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? cu_dcognome { get; set; }

    /// <summary>
    /// Nome sostituto d&apos;imposta rk &quot;D&quot;
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? cu_dnome { get; set; }

    /// <summary>
    /// Comune residenza sostituto d&apos;imposta rk D
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? cu_dcomune { get; set; }

    /// <summary>
    /// Provincia residenza sostituto d&apos;imposta rk D
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string? cu_dprov { get; set; }

    /// <summary>
    /// Cap residenza sostituto d&apos;imposta rk D
    /// </summary>
    [StringLength(10)]
    [Unicode(false)]
    public string? cu_dcap { get; set; }

    /// <summary>
    /// Indirizzo residenza sostituto d&apos;imposta rk D
    /// </summary>
    [StringLength(70)]
    [Unicode(false)]
    public string? cu_dindir { get; set; }

    /// <summary>
    /// Telefono o Fax  residenza sostituto d&apos;imposta rk D (solo numeri)
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string? cu_dtelef { get; set; }

    /// <summary>
    /// E-mail  sostituto d&apos;imposta rk D
    /// </summary>
    [StringLength(100)]
    [Unicode(false)]
    public string? cu_demail { get; set; }

    /// <summary>
    /// Codice attività prevalente sostituto d&apos;imposta rk D
    /// </summary>
    [StringLength(10)]
    [Unicode(false)]
    public string? cu_dcodatt { get; set; }

    /// <summary>
    /// Numero sede d&apos;imposta rk D
    /// </summary>
    [StringLength(10)]
    [Unicode(false)]
    public string cu_dsede { get; set; } = null!;

    /// <summary>
    /// Codice Fiscale dipendente, pensionato o altro recettore delle somme rk D
    /// </summary>
    [StringLength(16)]
    [Unicode(false)]
    public string? cu_dcodfisdip { get; set; }

    /// <summary>
    /// Cognome dipendente/percettore rk &quot;D&quot;
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? cu_dcognomedip { get; set; }

    /// <summary>
    /// Nome dipendente/percettore rk &quot;D&quot;
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? cu_dnomedip { get; set; }

    /// <summary>
    /// Sesso dipendente/percettore rk &quot;D&quot;
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string cu_dsesso { get; set; } = null!;

    /// <summary>
    /// Data nascita dipendente/percettore rk &quot;D&quot;
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? cu_ddatnasc { get; set; }

    /// <summary>
    /// Comune nascita dipendente/percettore rk &quot;D&quot;
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? cu_dcitnasc { get; set; }

    /// <summary>
    /// Provincia di nascita dipendente/percettore rk &quot;D&quot;
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string? cu_dpronasc { get; set; }

    /// <summary>
    /// Categoria aprticolare dipendente/percettore rk &quot;D&quot;
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string? cu_dcateg { get; set; }

    /// <summary>
    /// Eventi eccezionali dipendente/percettore rk &quot;D&quot;
    /// </summary>
    public int cu_deventi { get; set; }

    /// <summary>
    /// Casi si esplusione dalla precompilata dipendente/percettore rk &quot;D&quot;
    /// </summary>
    public int cu_desclusi { get; set; }

    /// <summary>
    /// Comune domicilio fiscale al 01/01/14 rk D
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? cu_dcomune14 { get; set; }

    /// <summary>
    /// Prov domicilio fiscale al 01/01/14 rk D
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string? cu_dprov14 { get; set; }

    /// <summary>
    /// Cod comune domicilio fiscale al 01/01/14 rk D
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string? cu_dcodcomu14 { get; set; }

    /// <summary>
    /// Comune domicilio fiscale al 01/01/15 rk D
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? cu_dcomune15 { get; set; }

    /// <summary>
    /// Prov domicilio fiscale al 01/01/15 rk D
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string? cu_dprov15 { get; set; }

    /// <summary>
    /// Cod comune domicilio fiscale al 01/01/15 rk D
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string? cu_dcodcomu15 { get; set; }

    /// <summary>
    /// Codice Fiscale legale rappresentante rk D
    /// </summary>
    [StringLength(16)]
    [Unicode(false)]
    public string? cu_dcodfisrapp { get; set; }

    /// <summary>
    /// cod. identificativo fiscale estero  rk D
    /// </summary>
    [StringLength(28)]
    [Unicode(false)]
    public string? cu_dcodfisest { get; set; }

    /// <summary>
    /// Località di residenza estera  rk D
    /// </summary>
    [StringLength(100)]
    [Unicode(false)]
    public string? cu_dcitest { get; set; }

    /// <summary>
    /// Indirizzo di residenza estero  rk D
    /// </summary>
    [StringLength(100)]
    [Unicode(false)]
    public string? cu_dindirest { get; set; }

    /// <summary>
    /// Cod. stato estero rk D (tabstat.tb_cod770)
    /// </summary>
    public short cu_dcodstatest { get; set; }

    /// <summary>
    /// data firma rk D
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? cu_ddatfirm { get; set; }

    /// <summary>
    /// firma sostituto d&apos;imposta rk D
    /// </summary>
    public short? cu_dfirma { get; set; }

    /// <summary>
    /// Conto percipiente
    /// </summary>
    public int cu_dconto { get; set; }

    /// <summary>
    /// Causale rk H
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string? cu_hcausale { get; set; }

    /// <summary>
    /// Anno rk H
    /// </summary>
    public short cu_hanno { get; set; }

    /// <summary>
    /// Anticipazione rk H
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? cu_hanticip { get; set; }

    /// <summary>
    /// Lordo corrisposto rk H
    /// </summary>
    [Column(TypeName = "money")]
    public decimal cu_htotlordo { get; set; }

    /// <summary>
    /// Non soggetti rk H
    /// </summary>
    [Column(TypeName = "money")]
    public decimal cu_hnonsogg { get; set; }

    /// <summary>
    /// Codice rk H
    /// </summary>
    public short cu_hcodice { get; set; }

    /// <summary>
    /// Altri non soggetti rk H
    /// </summary>
    [Column(TypeName = "money")]
    public decimal cu_haltrinonsogg { get; set; }

    /// <summary>
    /// Imponibile rk H
    /// </summary>
    [Column(TypeName = "money")]
    public decimal cu_himpon { get; set; }

    /// <summary>
    /// Ritenute a titolo di acconto rk H
    /// </summary>
    [Column(TypeName = "money")]
    public decimal cu_hritacc { get; set; }

    /// <summary>
    /// Ritenute a titolo di imposta rk H
    /// </summary>
    [Column(TypeName = "money")]
    public decimal cu_hritimp { get; set; }

    /// <summary>
    /// Ritenute sospese rk H
    /// </summary>
    [Column(TypeName = "money")]
    public decimal cu_hritsosp { get; set; }

    /// <summary>
    /// Addizionale regionale a titolo di acconto rk H
    /// </summary>
    [Column(TypeName = "money")]
    public decimal cu_haddregacc { get; set; }

    /// <summary>
    /// Addizionale regionale a titolo di imposta rk H
    /// </summary>
    [Column(TypeName = "money")]
    public decimal cu_haddregimp { get; set; }

    /// <summary>
    /// Addizionale regionale sospesa rk H
    /// </summary>
    [Column(TypeName = "money")]
    public decimal cu_haddregsosp { get; set; }

    /// <summary>
    /// Addizionale comunale a titolo di acconto rk H
    /// </summary>
    [Column(TypeName = "money")]
    public decimal cu_haddcomacc { get; set; }

    /// <summary>
    /// Addizionale comunale a titolo di imposta rk H
    /// </summary>
    [Column(TypeName = "money")]
    public decimal cu_haddcomimp { get; set; }

    /// <summary>
    /// Addizionale comunale sospesa rk H
    /// </summary>
    [Column(TypeName = "money")]
    public decimal cu_haddcomsosp { get; set; }

    /// <summary>
    /// Imponibile anni precedenti rk H
    /// </summary>
    [Column(TypeName = "money")]
    public decimal cu_himponprec { get; set; }

    /// <summary>
    /// Ritenute anni precedenti rk H
    /// </summary>
    [Column(TypeName = "money")]
    public decimal cu_hritprec { get; set; }

    /// <summary>
    /// ritenuta previdenziale carico ditta rk H
    /// </summary>
    [Column(TypeName = "money")]
    public decimal cu_hprritenutdit { get; set; }

    /// <summary>
    /// ritenuta prev. carico percipiente rk H
    /// </summary>
    [Column(TypeName = "money")]
    public decimal cu_hprritenutper { get; set; }

    /// <summary>
    /// spese rimborsate rk H
    /// </summary>
    [Column(TypeName = "money")]
    public decimal cu_hsperimb { get; set; }

    /// <summary>
    /// ritenute rimborsate rk H
    /// </summary>
    [Column(TypeName = "money")]
    public decimal cu_hritrimb { get; set; }

    /// <summary>
    /// File PDF generato
    /// </summary>
    [StringLength(255)]
    public string? cu_filedich { get; set; }

    /// <summary>
    /// Non residenti Schumacker rk D (tabstat.tb_cod770)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string cu_dschumacker { get; set; } = null!;

    /// <summary>
    /// RK &apos;H&apos;: Codice Fiscale Ente Previdenziale
    /// </summary>
    [StringLength(16)]
    [Unicode(false)]
    public string? cu_hcfentreprev { get; set; }

    /// <summary>
    /// RK &apos;H&apos;: Denominazione Ente Previdenziale
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? cu_hentreprev { get; set; }

    /// <summary>
    /// RK &apos;H&apos;: Codice Ente Previdenziale
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? cu_hcodenteprev { get; set; }

    /// <summary>
    /// RK &apos;H&apos;: Codice Azienda
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? cu_hcodiceazienda { get; set; }

    /// <summary>
    /// RK &apos;H&apos;: Categoria
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? cu_hcategoria { get; set; }

    /// <summary>
    /// RK &apos;H&apos;: Altri Contributi
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string cu_haltricontrib { get; set; } = null!;

    /// <summary>
    /// RK &apos;H&apos;: Importo altri contributi
    /// </summary>
    [Column(TypeName = "money")]
    public decimal cu_himpaltricontrib { get; set; }

    /// <summary>
    /// RK &apos;H&apos;: Contributi dovuti
    /// </summary>
    [Column(TypeName = "money")]
    public decimal cu_hcontribdovuti { get; set; }

    /// <summary>
    /// RK &apos;H&apos;: Contributi versati
    /// </summary>
    [Column(TypeName = "money")]
    public decimal cu_hcontribversati { get; set; }

    /// <summary>
    /// RK &apos;H&apos;: Somme corrisposte prima della data del fallimento
    /// </summary>
    [Column(TypeName = "money")]
    public decimal cu_hsommefallimento { get; set; }

    /// <summary>
    /// RK &apos;H&apos;: Somme corrisposte dal curatore/commissario
    /// </summary>
    [Column(TypeName = "money")]
    public decimal cu_hsommecuratore { get; set; }

    /// <summary>
    /// RK &apos;H&apos;: Codice Fiscale (Redditi erogati da altri soggetti)
    /// </summary>
    [StringLength(16)]
    [Unicode(false)]
    public string? cu_hcfaltrisogg { get; set; }

    /// <summary>
    /// RK &apos;H&apos;: Imponibile (Redditi erogati da altri soggetti)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal cu_himponibaltrisogg { get; set; }

    /// <summary>
    /// RK &apos;H&apos;: Ritenute a titolo di acconto (Redditi erogati da altri soggetti)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal cu_hritaccaltrisogg { get; set; }

    /// <summary>
    /// RK &apos;H&apos;: Ritenute a titolo d&apos;imposta (Redditi erogati da altri soggetti)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal cu_hritimpaltrisogg { get; set; }

    /// <summary>
    /// RK &apos;H&apos;: Ritenute sospese (Redditi erogati da altri soggetti)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal cu_hritsospaltrisogg { get; set; }

    /// <summary>
    /// RK &apos;H&apos;: Addizionale regionale a titolo d&apos;acconto (Redditi erogati da altri soggetti)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal cu_haddregaccaltri { get; set; }

    /// <summary>
    /// RK &apos;H&apos;: Addizionale regionale a titolo d&apos;imposta (Redditi erogati da altri soggetti)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal cu_haddregimpaltri { get; set; }

    /// <summary>
    /// RK &apos;H&apos;: Addizionale regionale sospesa (Redditi erogati da altri soggetti)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal cu_haddregsospaltri { get; set; }

    /// <summary>
    /// RK &apos;H&apos;: Addizionale comunale a titolo d&apos;acconto (Redditi erogati da altri soggetti)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal cu_haddcomaccaltri { get; set; }

    /// <summary>
    /// RK &apos;H&apos;: Addizionale comunale a titolo d&apos;imposta (Redditi erogati da altri soggetti)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal cu_haddcomimpaltri { get; set; }

    /// <summary>
    /// RK &apos;H&apos;: Addizionale comunale sospesa (Redditi erogati da altri soggetti)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal cu_haddcomsospaltri { get; set; }

    /// <summary>
    /// RK &apos;H&apos;: Codice Fiscale sezione lavoro autonomo e redditi diversi (Casi particolari operazioni straordinarie)
    /// </summary>
    [StringLength(16)]
    [Unicode(false)]
    public string? cu_hcfpartauton { get; set; }

    /// <summary>
    /// RK &apos;H&apos;: Codice Fiscale sezione pignoramento presso terzi (Casi particolari operazioni straordinarie)
    /// </summary>
    [StringLength(16)]
    [Unicode(false)]
    public string? cu_hcfpartpressoterzi { get; set; }

    /// <summary>
    /// RK &apos;H&apos;: Codice Fiscale sezione indennità di esproprio (Casi particolari operazioni straordinarie)
    /// </summary>
    [StringLength(16)]
    [Unicode(false)]
    public string? cu_hcfpartesproprio { get; set; }

    /// <summary>
    /// RK &apos;H&apos;: Codice Fiscale debitore principale (AU001101) (Somme liquidate a seguito di pignoramento verso terzi)
    /// </summary>
    [StringLength(16)]
    [Unicode(false)]
    public string? cu_hcfdebitoreprinc1 { get; set; }

    /// <summary>
    /// RK &apos;H&apos;: Somme erogate (AU001102) (Somme liquidate a seguito di pignoramento verso terzi)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal cu_hsommeerogate1 { get; set; }

    /// <summary>
    /// RK &apos;H&apos;: Ritenute operate (AU001103) (Somme liquidate a seguito di pignoramento verso terzi)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal cu_hritenuteoperate1 { get; set; }

    /// <summary>
    /// RK &apos;H&apos;: Ritenute non operate (AU001104) (Somme liquidate a seguito di pignoramento verso terzi)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string cu_hritnonoperate1 { get; set; } = null!;

    /// <summary>
    /// RK &apos;H&apos;: Codice Fiscale debitore principale (AU001105) (Somme liquidate a seguito di pignoramento verso terzi)
    /// </summary>
    [StringLength(16)]
    [Unicode(false)]
    public string? cu_hcfdebitoreprinc2 { get; set; }

    /// <summary>
    /// RK &apos;H&apos;: Somme erogate (AU001106) (Somme liquidate a seguito di pignoramento verso terzi)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal cu_hsommeerogate2 { get; set; }

    /// <summary>
    /// RK &apos;H&apos;: Ritenute operate (AU001107) (Somme liquidate a seguito di pignoramento verso terzi)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal cu_hritenuteoperate2 { get; set; }

    /// <summary>
    /// RK &apos;H&apos;: Ritenute non operate (AU001108) (Somme liquidate a seguito di pignoramento verso terzi)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string cu_hritnonoperate2 { get; set; } = null!;

    /// <summary>
    /// RK &apos;H&apos;: Indennità di esproprio e risarcimento del danno - Somme corrisposte (Somme corrisposte a titolo di indennità di esproprio)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal cu_hsommecorrespr { get; set; }

    /// <summary>
    /// RK &apos;H&apos;: Indennità di esproprio e risarcimento del danno - Ritenute operate (Somme corrisposte a titolo di indennità di esproprio)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal cu_hritenoperespr { get; set; }

    /// <summary>
    /// RK &apos;H&apos;: Altre indennità ed interessi - Somme corrisposte (Somme corrisposte a titolo di indennità di esproprio)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal cu_hindensommecorr { get; set; }

    /// <summary>
    /// RK &apos;H&apos;: Altre indennità ed interessi - Ritenute operate (Somme corrisposte a titolo di indennità di esproprio)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal cu_hindenritenutop { get; set; }

    /// <summary>
    /// RK &apos;H&apos;: Indennità di esproprio e risarcimento e risarcimento del danno - Somme corrisposte (Somme corrisposte a titolo di indennità di esproprio)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal cu_hindenessomme { get; set; }

    /// <summary>
    /// RK &apos;H&apos;: Indennità di esproprio e risarcimento e risarcimento del danno - Ritenute operate (Somme corrisposte a titolo di indennità di esproprio)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal cu_hindenesritenute { get; set; }

    /// <summary>
    /// RK &apos;H&apos;: Altre indennità ed interessi - Somme corrisposte (Somme corrisposte a titolo di indennità di esproprio)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal cu_haltreindennsomme { get; set; }

    /// <summary>
    /// RK &apos;H&apos;: Altre indennità ed interessi - Ritenute operate (Somme corrisposte a titolo di indennità di esproprio)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal cu_haltreindennritenute { get; set; }

    /// <summary>
    /// Codice fusione comune per campo in file PDF
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string? cu_dcodfusionecomune { get; set; }

    /// <summary>
    /// RK &apos;H&apos;: Somme erogate non tassate 1 (Somme corrisposte a titolo di indennità di esproprio)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal cu_hsommeerognt1 { get; set; }

    /// <summary>
    /// RK &apos;H&apos;: Somme erogate non tassate 2 (Somme corrisposte a titolo di indennità di esproprio)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal cu_hsommeerognt2 { get; set; }

    /// <summary>
    /// Codice fusione comune per campo in file PDF (anno riferimento comunicazione)
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string? cu_dcodfusionecomune1 { get; set; }

    /// <summary>
    /// RK &apos;H&apos;: Somme restituite al netto della ritenuta subita (da CU 2021)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal cu_hrestnettorit { get; set; }

    /// <summary>
    /// Stato estero (da CU 2021) rk D (tabstat.tb_cod770)
    /// </summary>
    public short cu_dstatoestero { get; set; }

    /// <summary>
    /// Eventi eccezionali sostituto d&apos;imposta rk &quot;B&quot;
    /// </summary>
    public int cu_beventi { get; set; }

    /// <summary>
    /// Caso particolare sezione rappresentante fiscale (record B)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string cu_brapprpart { get; set; } = null!;

    /// <summary>
    /// Codice fiscale nuovo sostituto (record D)
    /// </summary>
    [StringLength(11)]
    [Unicode(false)]
    public string? cu_dcodfisnewsost { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string cu_dluogoatti { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string cu_dfrontaliere { get; set; } = null!;

    [StringLength(2)]
    [Unicode(false)]
    public string cu_htiporapp { get; set; } = null!;

    [Column(TypeName = "money")]
    public decimal cu_himpfranchigia { get; set; }
}
