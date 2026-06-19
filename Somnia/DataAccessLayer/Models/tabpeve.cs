using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Personalizzazione vendite
/// </summary>
[Table("tabpeve")]
public partial class tabpeve
{
    /// <summary>
    /// Cod. (1 sempre)
    /// </summary>
    [Key]
    public short tb_codpeve { get; set; }

    /// <summary>
    /// caus. emiss. fattura
    /// </summary>
    public short tb_cauemft { get; set; }

    /// <summary>
    /// caus. emiss nota accredito
    /// </summary>
    public short tb_caunoac { get; set; }

    /// <summary>
    /// Causale incasso
    /// </summary>
    public short tb_cauinc { get; set; }

    /// <summary>
    /// Cod. iva escl art 15
    /// </summary>
    public short tb_iva15 { get; set; }

    /// <summary>
    /// Cod. iva rimborso spese accessorie scaglione 1
    /// </summary>
    public short tb_ivainc { get; set; }

    /// <summary>
    /// Conto cassa
    /// </summary>
    public int tb_concas { get; set; }

    /// <summary>
    /// Conto abbuoni attivi
    /// </summary>
    public int tb_conabat { get; set; }

    /// <summary>
    /// Conto abbuoni passivi
    /// </summary>
    public int tb_conabpa { get; set; }

    /// <summary>
    /// Conto omaggi (costo)
    /// </summary>
    public int tb_conomag { get; set; }

    /// <summary>
    /// Conto rimborso spese bolli
    /// </summary>
    public int tb_conribo { get; set; }

    /// <summary>
    /// Conto rimborso spese incasso
    /// </summary>
    public int tb_conriin { get; set; }

    /// <summary>
    /// Conto rimborso spese access. (trasp+imballo)
    /// </summary>
    public int tb_conriac { get; set; }

    /// <summary>
    /// Tipo bolla-fattura di default per doc emessi
    /// </summary>
    public short tb_vtipobf { get; set; }

    /// <summary>
    /// Controp. testa doc. emessi
    /// </summary>
    public short tb_vcontro { get; set; }

    /// <summary>
    /// Magazzino testata doc emessi
    /// </summary>
    public short tb_vmagazz { get; set; }

    /// <summary>
    /// caus. magazzino testata doc emessi
    /// </summary>
    public short tb_vcaumag { get; set; }

    /// <summary>
    /// Listino test. doc emessi
    /// </summary>
    public short tb_vlistin { get; set; }

    /// <summary>
    /// Scorporo testata
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_vscorpo { get; set; } = null!;

    /// <summary>
    /// causale trasporto
    /// </summary>
    public short tb_vcautra { get; set; }

    /// <summary>
    /// A cura del Mitt Dest Vett
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_vacurad { get; set; } = null!;

    /// <summary>
    /// Proponi data-ora trasporto
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_vdatora { get; set; } = null!;

    /// <summary>
    /// Causale emissione corrispettivi
    /// </summary>
    public short tb_caucorr { get; set; }

    public int tb_concauz { get; set; }

    /// <summary>
    /// Causale registraz. PN storno omaggi
    /// </summary>
    public short tb_caustom { get; set; }

    /// <summary>
    /// causale emissione fatt. esigibilità differita
    /// </summary>
    public short tb_cauemfs { get; set; }

    /// <summary>
    /// Cod. cliente &apos;Privato&apos; (conto)
    /// </summary>
    public int tb_conclpriv { get; set; }

    /// <summary>
    /// Cod. sottoconto crediti da ric. fisc. non incassata (cessioni)
    /// </summary>
    public int tb_concrrfc { get; set; }

    /// <summary>
    /// Cod. sottoconto crediti da ric. fisc. non incassata (prestazionii)
    /// </summary>
    public int tb_concrrfp { get; set; }

    /// <summary>
    /// Cod. sottoconto Iva da ric. fisc. non incassata (prestazioni)
    /// </summary>
    public int tb_conivrfp { get; set; }

    /// <summary>
    /// Cod.Caus. R.F. tot.incassata (cessioni)
    /// </summary>
    public short tb_caurfincc { get; set; }

    /// <summary>
    /// Cod.Caus. R.F. parz.incassata (cessioni)
    /// </summary>
    public short tb_caurfparc { get; set; }

    /// <summary>
    /// Cod.Caus. R.F. non.incassata (cessioni)
    /// </summary>
    public short tb_caurfnonc { get; set; }

    /// <summary>
    /// Cod.Caus. R.F. riemissione (cessioni)
    /// </summary>
    public short tb_caurfriec { get; set; }

    /// <summary>
    /// Cod.Caus. R.F. tot.incassata (prestaz.)
    /// </summary>
    public short tb_caurfincp { get; set; }

    /// <summary>
    /// Cod.Caus. R.F. parz.incassata (prestaz.)
    /// </summary>
    public short tb_caurfparp { get; set; }

    /// <summary>
    /// Cod.Caus. R.F. non.incassata (prestaz.)
    /// </summary>
    public short tb_caurfnonp { get; set; }

    /// <summary>
    /// Cod.Caus. R.F. riemissione (prestaz.)
    /// </summary>
    public short tb_caurfriep { get; set; }

    /// <summary>
    /// caus. emiss nota accredito ad esig. differita
    /// </summary>
    public short tb_caunoaf { get; set; }

    /// <summary>
    /// Contro cassa
    /// </summary>
    public short tb_contrcas { get; set; }

    /// <summary>
    /// Conrto abbuoni attivi
    /// </summary>
    public short tb_contrabat { get; set; }

    /// <summary>
    /// Contro abbuoni passivi
    /// </summary>
    public short tb_contrabpa { get; set; }

    /// <summary>
    /// Contro omaggi (costo)
    /// </summary>
    public short tb_contromag { get; set; }

    /// <summary>
    /// Contro rimborso spese bolli
    /// </summary>
    public short tb_contrribo { get; set; }

    /// <summary>
    /// Contro rimborso spese incasso
    /// </summary>
    public short tb_contrriin { get; set; }

    /// <summary>
    /// Contro rimborso spese access. (trasp+imballo)
    /// </summary>
    public short tb_contrriac { get; set; }

    /// <summary>
    /// Controp. sottoconto crediti da ric. fisc. non incassata (cessioni)
    /// </summary>
    public short tb_contrcrrfc { get; set; }

    /// <summary>
    /// Controp. sottoconto crediti da ric. fisc. non incassata (prestazionii)
    /// </summary>
    public short tb_contrcrrfp { get; set; }

    /// <summary>
    /// Controp. sottoconto Iva da ric. fisc. non incassata (prestazioni)
    /// </summary>
    public short tb_contrivrfp { get; set; }

    public short tb_contrcauz { get; set; }

    /// <summary>
    /// controp. cliente &apos;Privato&apos; (conto)
    /// </summary>
    public short tb_contrclpriv { get; set; }

    /// <summary>
    /// Conto spese imballi
    /// </summary>
    public int tb_contimba { get; set; }

    /// <summary>
    /// Controp. spese imballi
    /// </summary>
    public short tb_contrimba { get; set; }

    /// <summary>
    /// caus. emiss nota accredito autotrasp. (non gestito per ora)
    /// </summary>
    public short tb_caunoacat { get; set; }

    /// <summary>
    /// caus. emiss fattura autotrasp. (non gestito per ora) &apos;  fin qui 11
    /// </summary>
    public short tb_cauemftat { get; set; }

    /// <summary>
    /// Tipo bolla-fattura resi clienti (stanziamenti)
    /// </summary>
    public short tb_tpbfrescli { get; set; }

    /// <summary>
    /// Tipo bolla-fattura resi fornit (stanziamenti)
    /// </summary>
    public short tb_tpbfresfor { get; set; }

    /// <summary>
    /// soglia applicazione 2.o cod. pagamento (NON GESTITO Per ORA )  (rel 13)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_sogliapag { get; set; }

    /// <summary>
    /// causale emissione fatt. IVA DI CASSA---- &apos; DA QUI BUS 15/2010
    /// </summary>
    public short tb_cauemfic { get; set; }

    /// <summary>
    /// caus. emiss nota accredito IVA DI CASSA--- &apos; DA QUI BUS15/2010
    /// </summary>
    public short tb_caunoaic { get; set; }

    /// <summary>
    /// Causale storno incasso su ddt emessi --- &apos;da qui bus16/net2011
    /// </summary>
    public short tb_caustib { get; set; }

    /// <summary>
    /// Data fine validità cod. iva  rimborso spese accessorie scaglione 2
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tb_datfinivainc2 { get; set; }

    /// <summary>
    /// Cod. iva rimborso spese accessorie scaglione 2
    /// </summary>
    public short tb_ivainc2 { get; set; }

    /// <summary>
    /// Data fine validità cod. iva  rimborso spese accessorie scaglione 3
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tb_datfinivainc3 { get; set; }

    /// <summary>
    /// Cod. iva rimborso spese accessorie scaglione 3
    /// </summary>
    public short tb_ivainc3 { get; set; }

    /// <summary>
    /// Causale per movimenti di cassa GPV
    /// </summary>
    public short tb_caucasgpv { get; set; }

    /// <summary>
    /// Tipo bolla-fattura per FATTURE IMMEDIATE EMESSE
    /// </summary>
    public short tb_tipobfrka { get; set; }

    /// <summary>
    /// Tipo bolla-fattura per DDT EMESSI
    /// </summary>
    public short tb_tipobfrkb { get; set; }

    /// <summary>
    /// Tipo bolla-fattura per CORRISPETTIVI EMESSI
    /// </summary>
    public short tb_tipobfrkc { get; set; }

    /// <summary>
    /// Tipo bolla-fattura per NOTE ADDEBITO EMESSE
    /// </summary>
    public short tb_tipobfrke { get; set; }

    /// <summary>
    /// Tipo bolla-fattura per RIC FISC EMESSE
    /// </summary>
    public short tb_tipobfrkf { get; set; }

    /// <summary>
    /// Tipo bolla-fattura per RIEM. RIC FISC EMESSE
    /// </summary>
    public short tb_tipobfrki { get; set; }

    /// <summary>
    /// Tipo bolla-fattura per NOTE ACCRED EMESSE
    /// </summary>
    public short tb_tipobfrkn { get; set; }

    /// <summary>
    /// Tipo bolla-fattura per FATTURE/RIC FISC EMESSE
    /// </summary>
    public short tb_tipobfrks { get; set; }

    /// <summary>
    /// Tipo bolla-fattura per IMPEGNI CLIENTI/IMP CLIENTI APERTI
    /// </summary>
    public short tb_tipobfrkr { get; set; }

    /// <summary>
    /// Tipo bolla-fattura per IMPEGNI DI TRASFERIMENTO
    /// </summary>
    public short tb_tipobfrkx { get; set; }

    /// <summary>
    /// Tipo bolla-fattura per PREVENTIVI
    /// </summary>
    public short tb_tipobfrkq { get; set; }

    /// <summary>
    /// Tipo bolla-fattura per IMPEGNI DI COMMESSA
    /// </summary>
    public short tb_tipobfrko { get; set; }

    /// <summary>
    /// B2B (BN__MNCL): utenti di Business a cui inviare la motifica che dati anagrafici o ordini sono stati aggiunti/modificati (separati da &apos;;&apos;)
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? tb_b2badmin { get; set; }

    /// <summary>
    /// B2B (BN__MNCL): serie nuovi impegni clienti
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string tb_b2bserie { get; set; } = null!;

    /// <summary>
    /// B2B (BN__MNCL):  tipobf nuovi impegni clienti
    /// </summary>
    public short tb_b2btipobf { get; set; }

    /// <summary>
    /// anno collezione (anche zero) (TCO)
    /// </summary>
    public short tb_annotco { get; set; }

    /// <summary>
    /// cod. stagione (TCO)
    /// </summary>
    public short tb_codstag { get; set; }

    /// <summary>
    /// soglia (importo) al di sotto dei quali per gli omaggi si deve utilizzare tb_conomag2 al posto di tb_conomag (gli attuali 50,00 euro)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_sogliaomag { get; set; }

    /// <summary>
    /// Conto omaggi (costo) da usare se importo omaggi minore di tb_sogliaomag
    /// </summary>
    public int tb_conomag2 { get; set; }

    /// <summary>
    /// Contro omaggi (costo)  da usare se importo omaggi minore di tb_sogliaomag
    /// </summary>
    public short tb_contromag2 { get; set; }

    /// <summary>
    /// Elenco Tipi Documento per generazione automatica PDF
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? tb_elencodocpdf { get; set; }

    /// <summary>
    /// Perc. enasarco
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_perenas { get; set; }

    /// <summary>
    /// cod. ass. rit. acc. per privati (senza partita iva)
    /// </summary>
    public short tb_codrtacp { get; set; }

    /// <summary>
    /// Conto credito VS Enasarco
    /// </summary>
    public int tb_conaltriprev { get; set; }

    /// <summary>
    /// Conto credito VS Erario c/to ritenute
    /// </summary>
    public int tb_conritenut { get; set; }

    /// <summary>
    /// Controp credito VS Enasarco
    /// </summary>
    public int tb_contraltriprev { get; set; }

    /// <summary>
    /// Controp credito VS Erario c/to ritenute
    /// </summary>
    public int tb_contrritenut { get; set; }

    /// <summary>
    /// Conto costi non detraibili (es parte di iva in omaggi imponibile + imposta, senza rivalsa sull&apos;imposta)
    /// </summary>
    public int tb_concosnodet { get; set; }

    /// <summary>
    /// Contropartita costi non detraibili (es parte di iva in omaggi imponibile + imposta, senza rivalsa sull&apos;imposta)
    /// </summary>
    public int tb_contrcosnodet { get; set; }

    /// <summary>
    /// cod. ass. rit. acc. condomini
    /// </summary>
    public short tb_codrtacc { get; set; }

    /// <summary>
    /// B2B (BN__MNCL): modello nuovo ordine
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string tb_b2bmodello { get; set; } = null!;

    /// <summary>
    /// Visualizza scala sconti in programma &quot;Menu Cliente&quot; (BN__MNCL)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_visscalasconti { get; set; } = null!;

    /// <summary>
    /// Codice Articolo per generazione acconti
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string tb_codartacconti { get; set; } = null!;

    /// <summary>
    /// Codice Contropartita per generazione acconti
    /// </summary>
    public short tb_contropacconti { get; set; }

    /// <summary>
    /// Flag scorporo prezzo
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_flscorposs { get; set; } = null!;

    /// <summary>
    /// Codice Articolo Iva OSS
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string tb_codartoss { get; set; } = null!;

    /// <summary>
    /// Codice Iva OSS assolta in altro stato UE (natura N7)
    /// </summary>
    public short tb_ossn7 { get; set; }

    /// <summary>
    /// Codice Iva Fuori campo OSS (natura N1)
    /// </summary>
    public short tb_ossn1 { get; set; }

    /// <summary>
    /// Codice Iva per righe di sconto merce
    /// </summary>
    public short tb_ivascmerce { get; set; }
}
