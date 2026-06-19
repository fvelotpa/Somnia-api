using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "tm_tipork", "tm_anno", "tm_serie", "tm_numdoc", "tm_datregpn", "tm_numregpn", "tm_conto")]
[Table("fetestmag")]
public partial class fetestmag
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Tipo documento
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string tm_tipork { get; set; } = null!;

    /// <summary>
    /// Anno
    /// </summary>
    [Key]
    public short tm_anno { get; set; }

    /// <summary>
    /// Serie
    /// </summary>
    [Key]
    [StringLength(3)]
    [Unicode(false)]
    public string tm_serie { get; set; } = null!;

    /// <summary>
    /// Num. documento
    /// </summary>
    [Key]
    public int tm_numdoc { get; set; }

    /// <summary>
    /// Progressivo invio fattura elettronica 1.1.2   &lt;ProgressivoInvio&gt;
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string tm_idinvio { get; set; } = null!;

    /// <summary>
    /// nome file fattura elettronica
    /// </summary>
    [StringLength(255)]
    public string tm_nomefile { get; set; } = null!;

    /// <summary>
    /// Nel caso di un file xml con più fatture, è la posizione della fattura all&apos;interno del file generato
    /// </summary>
    public int tm_posizfile { get; set; }

    /// <summary>
    /// status invio: N = non inviato, I = inviato, S = scartata SDI, M = mancata consegna, C = consegnato, A = accettato D = accettato per decurrenza mazx. termini, R = rifiutato dal cliente
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tm_statusinvio { get; set; } = null!;

    /// <summary>
    /// Data/ ora ultima creazione file
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tm_ultagg { get; set; }

    /// <summary>
    /// Nome operatore
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string tm_opnome { get; set; } = null!;

    /// <summary>
    /// Data registrazione prinot
    /// </summary>
    [Key]
    [Column(TypeName = "datetime")]
    public DateTime tm_datregpn { get; set; }

    /// <summary>
    /// Numero registrazione prinot
    /// </summary>
    [Key]
    public int tm_numregpn { get; set; }

    /// <summary>
    /// Codice Cliente/fornitore
    /// </summary>
    [Key]
    public int tm_conto { get; set; }

    /// <summary>
    /// Cod. Tipo bolla/fattura
    /// </summary>
    public short tm_tipobf { get; set; }

    /// <summary>
    /// Codice Destinazione
    /// </summary>
    public int tm_coddest { get; set; }

    /// <summary>
    /// Cod. pagamento
    /// </summary>
    public short tm_codpaga { get; set; }

    /// <summary>
    /// Data inizio pagamento
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tm_datapag { get; set; }

    /// <summary>
    /// 1.1.1.1   &lt;IdPaese&gt;&lt;DatiTrasmissione&gt;
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string? tm_tridpaese { get; set; }

    /// <summary>
    /// 1.1.1.2   &lt;IdCodice&gt;&lt;DatiTrasmissione&gt;
    /// </summary>
    [StringLength(28)]
    [Unicode(false)]
    public string? tm_tridcodice { get; set; }

    /// <summary>
    /// 1.1.3   &lt;FormatoTrasmissione&gt;&lt;DatiTrasmissione&gt;
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string? tm_formtrasm { get; set; }

    /// <summary>
    /// 1.1.4   &lt;CodiceDestinatario&gt;&lt;DatiTrasmissione&gt;
    /// </summary>
    [StringLength(7)]
    [Unicode(false)]
    public string? tm_coddestin { get; set; }

    /// <summary>
    /// 1.1.5.1   &lt;Telefono&gt;&lt;DatiTrasmissione&gt;
    /// </summary>
    [StringLength(12)]
    [Unicode(false)]
    public string? tm_trconttel { get; set; }

    /// <summary>
    /// 1.1.5.2   &lt;Email&gt;&lt;DatiTrasmissione&gt;
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? tm_trcontmail { get; set; }

    /// <summary>
    /// 1.1.6   &lt;PECDestinatario&gt;&lt;DatiTrasmissione&gt;
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? tm_pecdestin { get; set; }

    /// <summary>
    /// 1.2.1.1.1   &lt;IdPaese&gt;&lt;CedentePrestatore&gt;
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string? tm_ceidpaese { get; set; }

    /// <summary>
    /// 1.2.1.1.2   &lt;IdCodice&gt;&lt;CedentePrestatore&gt;
    /// </summary>
    [StringLength(28)]
    [Unicode(false)]
    public string? tm_ceidcodice { get; set; }

    /// <summary>
    /// 1.2.1.2 &lt;CodiceFiscale&gt;&lt;CedentePrestatore&gt;
    /// </summary>
    [StringLength(16)]
    [Unicode(false)]
    public string? tm_cecodfis { get; set; }

    /// <summary>
    /// 1.2.1.3.1   &lt;Denominazione&gt;&lt;CedentePrestatore&gt;
    /// </summary>
    [StringLength(80)]
    [Unicode(false)]
    public string? tm_cedenom { get; set; }

    /// <summary>
    /// 1.2.1.3.2   &lt;Nome&gt;&lt;CedentePrestatore&gt;
    /// </summary>
    [StringLength(60)]
    [Unicode(false)]
    public string? tm_cenome { get; set; }

    /// <summary>
    /// 1.2.1.3.3   &lt;Cognome&gt;&lt;CedentePrestatore&gt;
    /// </summary>
    [StringLength(60)]
    [Unicode(false)]
    public string? tm_cecognome { get; set; }

    /// <summary>
    /// 1.2.1.3.4   &lt;Titolo&gt;&lt;CedentePrestatore&gt;
    /// </summary>
    [StringLength(10)]
    [Unicode(false)]
    public string? tm_cetitolo { get; set; }

    /// <summary>
    /// 1.2.1.3.5   &lt;CodEORI&gt;&lt;CedentePrestatore&gt;
    /// </summary>
    [StringLength(17)]
    [Unicode(false)]
    public string? tm_ceeori { get; set; }

    /// <summary>
    /// 1.2.1.4   &lt;AlboProfessionale&gt;&lt;CedentePrestatore&gt;
    /// </summary>
    [StringLength(60)]
    [Unicode(false)]
    public string? tm_cealbo { get; set; }

    /// <summary>
    /// 1.2.1.5   &lt;ProvinciaAlbo&gt;&lt;CedentePrestatore&gt;
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string? tm_ceproalbo { get; set; }

    /// <summary>
    /// 1.2.1.6   &lt;NumeroIscrizioneAlbo&gt;&lt;CedentePrestatore&gt;
    /// </summary>
    [StringLength(60)]
    [Unicode(false)]
    public string? tm_cenumalbo { get; set; }

    /// <summary>
    /// 1.2.1.7   &lt;DataIscrizioneAlbo&gt;&lt;CedentePrestatore&gt;
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tm_cedtalbo { get; set; }

    /// <summary>
    /// 1.2.1.8   &lt;RegimeFiscale&gt;&lt;CedentePrestatore&gt;
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string? tm_ceregfis { get; set; }

    /// <summary>
    /// 1.2.2.1   &lt;Indirizzo&gt; sede
    /// </summary>
    [StringLength(60)]
    [Unicode(false)]
    public string? tm_cesedeindir { get; set; }

    /// <summary>
    /// 1.2.2.2   &lt;NumeroCivico&gt; sede
    /// </summary>
    [StringLength(8)]
    [Unicode(false)]
    public string? tm_cesedenumciv { get; set; }

    /// <summary>
    /// 1.2.2.3   &lt;CAP&gt; sede
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string? tm_cesedecap { get; set; }

    /// <summary>
    /// 1.2.2.4   &lt;Comune&gt; sede
    /// </summary>
    [StringLength(60)]
    [Unicode(false)]
    public string? tm_cesedecomu { get; set; }

    /// <summary>
    /// 1.2.2.5   &lt;Provincia&gt; sede
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string? tm_cesedeprov { get; set; }

    /// <summary>
    /// 1.2.2.6   &lt;Nazione&gt; sede
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string? tm_cesedenaz { get; set; }

    /// <summary>
    /// 1.2.3.1   &lt;Indirizzo&gt; stabile organizzazione
    /// </summary>
    [StringLength(60)]
    [Unicode(false)]
    public string? tm_cestborindir { get; set; }

    /// <summary>
    /// 1.2.3.2   &lt;NumeroCivico&gt; stabile organizzazione
    /// </summary>
    [StringLength(8)]
    [Unicode(false)]
    public string? tm_cestbornumciv { get; set; }

    /// <summary>
    /// 1.2.3.3   &lt;CAP&gt; stabile organizzazione
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string? tm_cestborcap { get; set; }

    /// <summary>
    /// 1.2.3.4   &lt;Comune&gt; stabile organizzazione
    /// </summary>
    [StringLength(60)]
    [Unicode(false)]
    public string? tm_cestborcomu { get; set; }

    /// <summary>
    /// 1.2.3.5   &lt;Provincia&gt; stabile organizzazione
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string? tm_cestborprov { get; set; }

    /// <summary>
    /// 1.2.3.6   &lt;Nazione&gt; stabile organizzazione
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string? tm_cestbornaz { get; set; }

    /// <summary>
    /// 1.2.4.1   &lt;Ufficio&gt;  &lt;IscrizioneREA&gt;
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string? tm_cereauff { get; set; }

    /// <summary>
    /// 1.2.4.2   &lt;NumeroREA&gt; &lt;IscrizioneREA&gt;
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? tm_cereanum { get; set; }

    /// <summary>
    /// 1.2.4.3   &lt;CapitaleSociale&gt; &lt;IscrizioneREA&gt;
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? tm_cereacapsoc { get; set; }

    /// <summary>
    /// 1.2.4.4   &lt;SocioUnico&gt; &lt;IscrizioneREA&gt;
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string? tm_cereasocioun { get; set; }

    /// <summary>
    /// 1.2.4.5   &lt;StatoLiquidazione&gt; &lt;IscrizioneREA&gt;
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string? tm_cereastatoliq { get; set; }

    /// <summary>
    /// 1.2.5.1   &lt;Telefono&gt; &lt;Contatti&gt;
    /// </summary>
    [StringLength(12)]
    [Unicode(false)]
    public string? tm_ceconttel { get; set; }

    /// <summary>
    /// 1.2.5.2   &lt;Fax&gt; &lt;Contatti&gt;
    /// </summary>
    [StringLength(12)]
    [Unicode(false)]
    public string? tm_cecontfax { get; set; }

    /// <summary>
    /// 1.2.5.3   &lt;Email&gt; &lt;Contatti&gt;
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? tm_cecontmail { get; set; }

    /// <summary>
    /// 1.2.6   &lt;RiferimentoAmministrazione&gt;
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? tm_ceriferim { get; set; }

    /// <summary>
    /// 1.3.1.1.1   &lt;IdPaese&gt;&lt;RappresentanteFiscale&gt;
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string? tm_cerfidpaese { get; set; }

    /// <summary>
    /// 1.3.1.1.2   &lt;IdCodice&gt;&lt;RappresentanteFiscale&gt;
    /// </summary>
    [StringLength(28)]
    [Unicode(false)]
    public string? tm_cerfidcodice { get; set; }

    /// <summary>
    /// 1.3.1.2 &lt;CodiceFiscale&gt;&lt;RappresentanteFiscale&gt;&lt;CedentePrestatore&gt;
    /// </summary>
    [StringLength(16)]
    [Unicode(false)]
    public string? tm_cerfcodfis { get; set; }

    /// <summary>
    /// 1.3.1.3.1   &lt;Denominazione&gt;&lt;RappresentanteFiscale&gt;
    /// </summary>
    [StringLength(80)]
    [Unicode(false)]
    public string? tm_cerfdenom { get; set; }

    /// <summary>
    /// 1.3.1.3.2   &lt;Nome&gt;&lt;RappresentanteFiscale&gt;
    /// </summary>
    [StringLength(60)]
    [Unicode(false)]
    public string? tm_cerfnome { get; set; }

    /// <summary>
    /// 1.3.1.3.3   &lt;Cognome&gt;&lt;RappresentanteFiscale&gt;
    /// </summary>
    [StringLength(60)]
    [Unicode(false)]
    public string? tm_cerfcognome { get; set; }

    /// <summary>
    /// 1.3.1.3.4   &lt;Titolo&gt;&lt;RappresentanteFiscale&gt;
    /// </summary>
    [StringLength(10)]
    [Unicode(false)]
    public string? tm_cerftitolo { get; set; }

    /// <summary>
    /// 1.3.1.3.5   &lt;CodEORI&gt;&lt;RappresentanteFiscale&gt;
    /// </summary>
    [StringLength(17)]
    [Unicode(false)]
    public string? tm_cerfeori { get; set; }

    /// <summary>
    /// 1.4.1.1.1   &lt;IdPaese&gt;&lt;CessionarioCommittente&gt;
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string? tm_coidpaese { get; set; }

    /// <summary>
    /// 1.4.1.1.2   &lt;IdCodice&gt;&lt;CessionarioCommittente&gt;
    /// </summary>
    [StringLength(28)]
    [Unicode(false)]
    public string? tm_coidcodice { get; set; }

    /// <summary>
    /// 1.4.1.2 &lt;CodiceFiscale&gt;&lt;CessionarioCommittente&gt;
    /// </summary>
    [StringLength(16)]
    [Unicode(false)]
    public string? tm_cocodfis { get; set; }

    /// <summary>
    /// 1.4.1.3.1   &lt;Denominazione&gt;&lt;CessionarioCommittente&gt;
    /// </summary>
    [StringLength(80)]
    [Unicode(false)]
    public string? tm_codenom { get; set; }

    /// <summary>
    /// 1.4.1.3.2   &lt;Nome&gt;&lt;CessionarioCommittente&gt;
    /// </summary>
    [StringLength(60)]
    [Unicode(false)]
    public string? tm_conome { get; set; }

    /// <summary>
    /// 1.4.1.3.3   &lt;Cognome&gt;&lt;CessionarioCommittente&gt;
    /// </summary>
    [StringLength(60)]
    [Unicode(false)]
    public string? tm_cocognome { get; set; }

    /// <summary>
    /// 1.4.1.3.4   &lt;Titolo&gt;&lt;CessionarioCommittente&gt;
    /// </summary>
    [StringLength(10)]
    [Unicode(false)]
    public string? tm_cotitolo { get; set; }

    /// <summary>
    /// 1.4.1.3.5   &lt;CodEORI&gt;&lt;CessionarioCommittente&gt;
    /// </summary>
    [StringLength(17)]
    [Unicode(false)]
    public string? tm_coeori { get; set; }

    /// <summary>
    /// 1.4.2.1   &lt;Indirizzo&gt; sede
    /// </summary>
    [StringLength(60)]
    [Unicode(false)]
    public string? tm_cosedeindir { get; set; }

    /// <summary>
    /// 1.4.2.2   &lt;NumeroCivico&gt; sede
    /// </summary>
    [StringLength(8)]
    [Unicode(false)]
    public string? tm_cosedenumciv { get; set; }

    /// <summary>
    /// 1.4.2.3   &lt;CAP&gt; sede
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string? tm_cosedecap { get; set; }

    /// <summary>
    /// 1.4.2.4   &lt;Comune&gt; sede
    /// </summary>
    [StringLength(60)]
    [Unicode(false)]
    public string? tm_cosedecomu { get; set; }

    /// <summary>
    /// 1.4.2.5   &lt;Provincia&gt; sede
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string? tm_cosedeprov { get; set; }

    /// <summary>
    /// 1.4.2.6   &lt;Nazione&gt; sede
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string? tm_cosedenaz { get; set; }

    /// <summary>
    /// 1.4.3.1   &lt;Indirizzo&gt; stabile organizzazione
    /// </summary>
    [StringLength(60)]
    [Unicode(false)]
    public string? tm_costborindir { get; set; }

    /// <summary>
    /// 1.4.3.2   &lt;NumeroCivico&gt; stabile organizzazione
    /// </summary>
    [StringLength(8)]
    [Unicode(false)]
    public string? tm_costbornumciv { get; set; }

    /// <summary>
    /// 1.4.3.3   &lt;CAP&gt; stabile organizzazione
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string? tm_costborcap { get; set; }

    /// <summary>
    /// 1.4.3.4   &lt;Comune&gt; stabile organizzazione
    /// </summary>
    [StringLength(60)]
    [Unicode(false)]
    public string? tm_costborcomu { get; set; }

    /// <summary>
    /// 1.4.3.5   &lt;Provincia&gt; stabile organizzazione
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string? tm_costborprov { get; set; }

    /// <summary>
    /// 1.4.3.6   &lt;Nazione&gt; stabile organizzazione
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string? tm_costbornaz { get; set; }

    /// <summary>
    /// 1.4.4.1.1   &lt;IdPaese&gt;&lt;RappresentanteFiscale&gt;
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string? tm_corfidpaese { get; set; }

    /// <summary>
    /// 1.4.4.1.2   &lt;IdCodice&gt;&lt;RappresentanteFiscale&gt;
    /// </summary>
    [StringLength(28)]
    [Unicode(false)]
    public string? tm_corfidcodice { get; set; }

    /// <summary>
    /// 1.4.4.2   &lt;Denominazione&gt;&lt;RappresentanteFiscale&gt;
    /// </summary>
    [StringLength(80)]
    [Unicode(false)]
    public string? tm_corfdenom { get; set; }

    /// <summary>
    /// 1.4.4.3   &lt;Nome&gt;&lt;RappresentanteFiscale&gt;
    /// </summary>
    [StringLength(60)]
    [Unicode(false)]
    public string? tm_corfnome { get; set; }

    /// <summary>
    /// 1.4.4.4   &lt;Cognome&gt;&lt;RappresentanteFiscale&gt;
    /// </summary>
    [StringLength(60)]
    [Unicode(false)]
    public string? tm_corfcognome { get; set; }

    /// <summary>
    /// 1.5.1.1.1   &lt;IdPaese&gt;&lt;TerzoIntermediarioOSoggettoEmittente&gt;
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string? tm_coterzoidpaese { get; set; }

    /// <summary>
    /// 1.5.1.1.2   &lt;IdCodice&gt;&lt;TerzoIntermediarioOSoggettoEmittente&gt;
    /// </summary>
    [StringLength(28)]
    [Unicode(false)]
    public string? tm_coterzoidcodice { get; set; }

    /// <summary>
    /// 1.5.1.2 &lt;CodiceFiscale&gt;&lt;TerzoIntermediarioOSoggettoEmittente&gt;
    /// </summary>
    [StringLength(16)]
    [Unicode(false)]
    public string? tm_coterzocodfis { get; set; }

    /// <summary>
    /// 1.5.1.3.1   &lt;Denominazione&gt;&lt;TerzoIntermediarioOSoggettoEmittente&gt;
    /// </summary>
    [StringLength(80)]
    [Unicode(false)]
    public string? tm_coterzodenom { get; set; }

    /// <summary>
    /// 1.5.1.3.2   &lt;Nome&gt;&lt;TerzoIntermediarioOSoggettoEmittente&gt;
    /// </summary>
    [StringLength(60)]
    [Unicode(false)]
    public string? tm_coterzonome { get; set; }

    /// <summary>
    /// 1.5.1.3.3   &lt;Cognome&gt;&lt;TerzoIntermediarioOSoggettoEmittente&gt;
    /// </summary>
    [StringLength(60)]
    [Unicode(false)]
    public string? tm_coterzocognome { get; set; }

    /// <summary>
    /// 1.5.1.3.4   &lt;Titolo&gt;&lt;TerzoIntermediarioOSoggettoEmittente&gt;
    /// </summary>
    [StringLength(10)]
    [Unicode(false)]
    public string? tm_coterzotitolo { get; set; }

    /// <summary>
    /// 1.5.1.3.5   &lt;CodEORI&gt;&lt;TerzoIntermediarioOSoggettoEmittente&gt;
    /// </summary>
    [StringLength(17)]
    [Unicode(false)]
    public string? tm_coterzoeori { get; set; }

    /// <summary>
    /// 1.6   &lt;SoggettoEmittente&gt;
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string? tm_cosogemit { get; set; }

    /// <summary>
    /// 2.1.1.1   &lt;TipoDocumento&gt;
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string? tm_tipodoc { get; set; }

    /// <summary>
    /// 2.1.1.2   &lt;Divisa&gt;
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? tm_divisa { get; set; }

    /// <summary>
    /// 2.1.1.3   &lt;Data&gt;
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tm_datadoc { get; set; }

    /// <summary>
    /// 2.1.1.4   &lt;Numero&gt;
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? tm_numerodoc { get; set; }

    /// <summary>
    /// 2.1.1.5.1   &lt;TipoRitenuta&gt;
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string? tm_tiporit { get; set; }

    /// <summary>
    /// 2.1.1.5.2   &lt;ImportoRitenuta&gt;
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal tm_imprit { get; set; }

    /// <summary>
    /// 2.1.1.5.3   &lt;AliquotaRitenuta&gt;
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal tm_aliqrit { get; set; }

    /// <summary>
    /// 2.1.1.5.4   &lt;CausalePagamento&gt;
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string? tm_causpag { get; set; }

    /// <summary>
    /// 2.1.1.6.1   &lt;BolloVirtuale&gt;
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string? tm_bollovirt { get; set; }

    /// <summary>
    /// 2.1.1.6.2   &lt;ImportoBollo&gt;
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal tm_impbollo { get; set; }

    /// <summary>
    /// 2.1.1.9   &lt;ImportoTotaleDocumento&gt;
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal tm_totdoc { get; set; }

    /// <summary>
    /// 2.1.1.10   &lt;Arrotondamento&gt;
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal tm_arrotond { get; set; }

    /// <summary>
    /// 2.1.1.11   &lt;Causale&gt;
    /// </summary>
    [Unicode(false)]
    public string? tm_causale { get; set; }

    /// <summary>
    /// 2.1.1.12   &lt;Art73&gt;
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string? tm_art73 { get; set; }

    /// <summary>
    /// 2.1.7.1   &lt;RiferimentoFase&gt;; numeri separati da &quot;;&quot;. nel file va spezzato su più righe 
    /// </summary>
    [StringLength(100)]
    [Unicode(false)]
    public string? tm_datisal { get; set; }

    /// <summary>
    /// 2.1.9.1.1.1   &lt;IdPaese&gt;
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string? tm_vettidpaese { get; set; }

    /// <summary>
    /// 2.1.9.1.1.2   &lt;IdCodice&gt;
    /// </summary>
    [StringLength(28)]
    [Unicode(false)]
    public string? tm_vettidcodice { get; set; }

    /// <summary>
    /// 2.1.9.1.2   &lt;CodiceFiscale&gt;
    /// </summary>
    [StringLength(16)]
    [Unicode(false)]
    public string? tm_vettcodfis { get; set; }

    /// <summary>
    /// 2.1.9.1.3.1   &lt;Denominazione&gt;
    /// </summary>
    [StringLength(80)]
    [Unicode(false)]
    public string? tm_vettdenom { get; set; }

    /// <summary>
    /// 2.1.9.1.3.2   &lt;Nome&gt;
    /// </summary>
    [StringLength(60)]
    [Unicode(false)]
    public string? tm_vettnome { get; set; }

    /// <summary>
    /// 2.1.9.1.3.3   &lt;Cognome&gt;
    /// </summary>
    [StringLength(60)]
    [Unicode(false)]
    public string? tm_vettcognome { get; set; }

    /// <summary>
    /// 2.1.9.1.3.4   &lt;Titolo&gt;
    /// </summary>
    [StringLength(10)]
    [Unicode(false)]
    public string? tm_vetttitolo { get; set; }

    /// <summary>
    /// 2.1.9.1.3.5   &lt;CodEORI&gt;
    /// </summary>
    [StringLength(17)]
    [Unicode(false)]
    public string? tm_vetteori { get; set; }

    /// <summary>
    /// 2.1.9.1.4   &lt;NumeroLicenzaGuida&gt;
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? tm_vettlicenza { get; set; }

    /// <summary>
    /// 2.1.9.2   &lt;MezzoTrasporto&gt;
    /// </summary>
    [StringLength(80)]
    [Unicode(false)]
    public string? tm_mezzotrasp { get; set; }

    /// <summary>
    /// 2.1.9.3   &lt;CausaleTrasporto&gt;
    /// </summary>
    [StringLength(100)]
    [Unicode(false)]
    public string? tm_caustrasp { get; set; }

    /// <summary>
    /// 2.1.9.4   &lt;NumeroColli&gt;
    /// </summary>
    public int tm_collitrasp { get; set; }

    /// <summary>
    /// 2.1.9.5   &lt;Descrizione&gt;
    /// </summary>
    [StringLength(100)]
    [Unicode(false)]
    public string? tm_destrasp { get; set; }

    /// <summary>
    /// 2.1.9.6   &lt;UnitaMisuraPeso&gt;
    /// </summary>
    [StringLength(10)]
    [Unicode(false)]
    public string? tm_umpesotrasp { get; set; }

    /// <summary>
    /// 2.1.9.7   &lt;PesoLordo&gt;
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal tm_pesoltrasp { get; set; }

    /// <summary>
    /// 2.1.9.8   &lt;PesoNetto&gt;
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal tm_pesontrasp { get; set; }

    /// <summary>
    /// 2.1.9.9   &lt;DataOraRitiro&gt;
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tm_dataorarit { get; set; }

    /// <summary>
    /// 2.1.9.10   &lt;DataInizioTrasporto&gt;
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tm_datainitrasp { get; set; }

    /// <summary>
    /// 2.1.9.11   &lt;TipoResa&gt;
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? tm_tiporesa { get; set; }

    /// <summary>
    /// 2.1.9.12.1   &lt;Indirizzo&gt;
    /// </summary>
    [StringLength(60)]
    [Unicode(false)]
    public string? tm_resaindir { get; set; }

    /// <summary>
    /// 2.1.9.12.2   &lt;NumeroCivico&gt;
    /// </summary>
    [StringLength(8)]
    [Unicode(false)]
    public string? tm_resanumciv { get; set; }

    /// <summary>
    /// 2.1.9.12.3   &lt;CAP&gt;
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string? tm_resacap { get; set; }

    /// <summary>
    /// 2.1.9.12.4   &lt;Comune&gt;
    /// </summary>
    [StringLength(60)]
    [Unicode(false)]
    public string? tm_resacomu { get; set; }

    /// <summary>
    /// 2.1.9.12.5   &lt;Provincia&gt;
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string? tm_resaprov { get; set; }

    /// <summary>
    /// 2.1.9.12.6   &lt;Nazione&gt;
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string? tm_resanaz { get; set; }

    /// <summary>
    /// 2.1.9.13   &lt;DataOraConsegna&gt;
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tm_dataoracons { get; set; }

    /// <summary>
    /// 2.1.10.1   &lt;NumeroFatturaPrincipale&gt;
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? tm_ftprincnum { get; set; }

    /// <summary>
    /// 2.1.10.2   &lt;DataFatturaPrincipale&gt;
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tm_ftprincdata { get; set; }

    /// <summary>
    /// 2.3.1   &lt;Data&gt;
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tm_veicolodata { get; set; }

    /// <summary>
    /// 2.3.2   &lt;TotalePercorso&gt;
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? tm_veicolototp { get; set; }

    /// <summary>
    /// Versione BE in estrazione dati
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? tm_beversestrazione { get; set; }

    /// <summary>
    /// Versione BE in fase di generazione file
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? tm_beversgenfile { get; set; }

    /// <summary>
    /// Versione BD in estrazione dati
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? tm_bdversestrazione { get; set; }

    /// <summary>
    /// Versione BD in fase di generazione file
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? tm_bdversgenfile { get; set; }

    /// <summary>
    /// Data/ora consegna fattura al destinatario
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tm_dtoraconsdest { get; set; }

    /// <summary>
    /// Progressivo di invio file al Sistema di Interscambio
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? tm_idinviosdi { get; set; }

    /// <summary>
    /// Progressivo di invio file dell&apos;intermediario
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? tm_idinviointer { get; set; }

    /// <summary>
    /// Estrazione dati con routine personalizzate (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tm_custom { get; set; } = null!;

    /// <summary>
    /// N se elaborazione avviada da interfaccia consolle fattura elettronica, S se estrazione dati avviato in automatico al salvataggio di documenti di magazzino. valorizzato solo durante l&apos;estrazione dati, poi fisso = &apos;N&apos;
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tm_flmagaz { get; set; } = null!;

    /// <summary>
    /// Data/ora in cui ho iniziato a scrivere fetestmag (per la gestione della concorrenza)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tm_dtorains { get; set; }

    /// <summary>
    /// Tipo fattura ricevuta collegata ad autofattura
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tm_tiporkfatt { get; set; } = null!;

    /// <summary>
    /// Anno fattura ricevuta collegata ad autofattura
    /// </summary>
    public short tm_annofatt { get; set; }

    /// <summary>
    /// Serie fattura ricevuta collegata ad autofattura
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string tm_seriefatt { get; set; } = null!;

    /// <summary>
    /// Numero fattura ricevuta collegata ad autofattura
    /// </summary>
    public int tm_numfatt { get; set; }

    /// <summary>
    /// Note fattura elettronica
    /// </summary>
    [Unicode(false)]
    public string? tm_note { get; set; }

    /// <summary>
    /// Campo di testo libero 
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tm_campolibero { get; set; }

    /// <summary>
    /// Fattura elettronica stampata S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tm_flstampato { get; set; } = null!;

    /// <summary>
    /// Tipo di invio a sdi: 0 = non inviato, 1 = inviatro tramite doceasy, 2 = invio tramite pec, 3 = invio tramite hub3, 4 = invio tramite pec2
    /// </summary>
    public short tm_tipoinvio { get; set; }

    /// <summary>
    /// Archiviato su docEasy S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tm_dearchiv { get; set; } = null!;

    /// <summary>
    /// Data/ora ricezione file da parte dello SDI
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tm_dtoraricezione { get; set; }

    /// <summary>
    /// 2.1.2.1 NumeroFR (per fatture semplificate)
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? tm_numerofr { get; set; }

    /// <summary>
    /// 2.1.2.2 DataFR (per fatture semplificate)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tm_datafr { get; set; }

    /// <summary>
    /// 2.1.2.3 ElementiRettificati (per fatture semplificate)
    /// </summary>
    [StringLength(1000)]
    [Unicode(false)]
    public string? tm_elemrettif { get; set; }

    /// <summary>
    /// Doc. ricevuto da Inviare all&apos;AdE per conto di soggetti esonerati
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tm_docricinvia { get; set; } = null!;

    /// <summary>
    /// Estratto per consulente
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tm_flconsul { get; set; } = null!;

    /// <summary>
    /// Versione tracciato con cui è stata estratta/importata la fattura
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string tm_verstracciato { get; set; } = null!;

    /// <summary>
    /// Status file integrazione RSM
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tm_statusrsm { get; set; } = null!;

    /// <summary>
    /// Nome file integrazione RSM
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? tm_nomefilersm { get; set; }

    /// <summary>
    /// Riferimento conto lavoro prima di beni (intergazione RSM)
    /// </summary>
    [StringLength(200)]
    [Unicode(false)]
    public string? tm_rifcontolav { get; set; }

    /// <summary>
    /// Data documento correlato (integrazione RSM)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tm_datadoccorr { get; set; }

    /// <summary>
    /// Numero documento correlato (integrazione RSM)
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? tm_numdoccorr { get; set; }

    /// <summary>
    /// Vidimato
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tm_vidimato { get; set; } = null!;

    /// <summary>
    /// Data vidimazione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tm_datavidim { get; set; }

    /// <summary>
    /// Doc. emesso per variazioni contrattuali (FE RSM)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tm_varcontrat { get; set; } = null!;

    /// <summary>
    /// Ultimo riferimento conto lavoro (FE RSM)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tm_ultrifcl { get; set; } = null!;

    /// <summary>
    /// Data/ora invio a DocEasy
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tm_dtorainviode { get; set; }

    /// <summary>
    /// Progressivo invio file integrazione RSM
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? tm_progrinviorsm { get; set; }

    /// <summary>
    /// Tipork originario (x doc. manuali emessi portati in magazzino)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tm_tiporkorig { get; set; } = null!;

    /// <summary>
    /// Anno doc. originario (x doc. manuali emessi portati in magazzino)
    /// </summary>
    public short tm_annoorig { get; set; }

    /// <summary>
    /// Serie doc. originario (x doc. manuali emessi portati in magazzino)
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string tm_serieorig { get; set; } = null!;

    /// <summary>
    /// Numero doc. originario (x doc. manuali emessi portati in magazzino)
    /// </summary>
    public int tm_numdocorig { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string tm_ndhcheckinvio { get; set; } = null!;

    [StringLength(255)]
    [Unicode(false)]
    public string? tm_ndhzipinvio { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string tm_mailsent { get; set; } = null!;

    [Unicode(false)]
    public string? tm_mailinfo { get; set; }
}
