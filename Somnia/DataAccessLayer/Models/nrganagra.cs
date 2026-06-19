using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Anagrafica Clienti/fornitori/ e destinazioni-indirizzi  (per Energy)
/// </summary>
[Table("nrganagra")]
public partial class nrganagra
{
    /// <summary>
    /// cod ditta
    /// </summary>
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// numero progressivo di inserimento record
    /// </summary>
    [Key]
    public int an_progr { get; set; }

    /// <summary>
    /// Codice conto (cioè codice cliente) attribuito (per Business)
    /// </summary>
    public int an_conto { get; set; }

    /// <summary>
    /// Data ora immissione record
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? an_datins { get; set; }

    /// <summary>
    /// trattato S/N/F dal programma di destinazione &lt;-----
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string an_fltrattato { get; set; } = null!;

    /// <summary>
    /// Data trattamento da parte del prg di destinazione &lt;---
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? an_ultagg { get; set; }

    /// <summary>
    /// Cod. cliente utilizzato dalla procedura Energy
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? an_codnscol { get; set; }

    /// <summary>
    /// Tipo  : C= nuovo cliente D= nuova destinazione
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string an_tipork { get; set; } = null!;

    /// <summary>
    /// Cod. destinazione (=cod. indirizzo) attribuito da procedura Energy per Business (solo se tipork=&apos;D&apos;)
    /// </summary>
    public int an_coddest { get; set; }

    /// <summary>
    /// Titolo (es: Ing., spett. ecc)
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? an_titolo { get; set; }

    /// <summary>
    /// Rag.sociale/descrizione (C e D)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string an_descr1 { get; set; } = null!;

    /// <summary>
    /// Rag.sociale/descrione (2.a parte)  (C e D)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? an_descr2 { get; set; }

    /// <summary>
    /// Indirizzo  (C e D)
    /// </summary>
    [StringLength(70)]
    [Unicode(false)]
    public string? an_indir { get; set; }

    /// <summary>
    /// Cap  (C e D)
    /// </summary>
    [StringLength(10)]
    [Unicode(false)]
    public string? an_cap { get; set; }

    /// <summary>
    /// Citta&apos;/localita&apos;  (C e D)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? an_citta { get; set; }

    /// <summary>
    /// Cod. comune  (C e D)
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string? an_codcomu { get; set; }

    /// <summary>
    /// Provincia  (C e D)
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string? an_prov { get; set; }

    /// <summary>
    /// Stato  (C e D)
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? an_stato { get; set; }

    /// <summary>
    /// Sigla ricerca
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? an_siglaric { get; set; }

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
    /// Num.telefono  (C e D)
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string? an_telef { get; set; }

    /// <summary>
    /// Num. fax (C e D)
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string? an_faxtlx { get; set; }

    /// <summary>
    /// telefono cellulare
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string? an_cell { get; set; }

    /// <summary>
    /// Contatto (nome della persona)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? an_contatt { get; set; }

    /// <summary>
    /// Cod. zona  (C e D)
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

    /// <summary>
    /// Cod. Agente  (C e D)
    /// </summary>
    public short an_agente { get; set; }

    /// <summary>
    /// Cod. 2.o agente
    /// </summary>
    public short an_agente2 { get; set; }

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
    /// conto corrente   (3.a coord. bancaria, IBAN)
    /// </summary>
    [StringLength(70)]
    [Unicode(false)]
    public string? an_rifriba { get; set; }

    /// <summary>
    /// cin della banca/cliente
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string an_cin { get; set; } = null!;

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
    /// Note brevi (30 caratteri)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? an_note { get; set; }

    /// <summary>
    /// Note estese  (C e D)
    /// </summary>
    [Unicode(false)]
    public string? an_note2 { get; set; }

    /// <summary>
    /// Fido (mil lire o euro)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal an_fido { get; set; }

    /// <summary>
    /// Codice Mastro di CG
    /// </summary>
    public int an_codmast { get; set; }

    /// <summary>
    /// Indirizzo posta elettronica (C e D)
    /// </summary>
    [StringLength(100)]
    [Unicode(false)]
    public string? an_email { get; set; }

    /// <summary>
    /// Rating di affidamento (una sigla qualsiasi)
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? an_rating { get; set; }

    /// <summary>
    /// Cod. ns. banca (tabbanc)
    /// </summary>
    public short an_codbanc { get; set; }

    /// <summary>
    /// Conc. aut. privacy (S=si N=no blank = non definito)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string an_privacy { get; set; } = null!;

    /// <summary>
    /// Cod.canale di vendita
    /// </summary>
    public short an_codcana { get; set; }

    /// <summary>
    /// Classe provvigioni
    /// </summary>
    public short an_claprov { get; set; }

    /// <summary>
    /// Cod. conto fatturazione (se fattura va intestata a soggetto diverso )
    /// </summary>
    public int an_contfatt { get; set; }

    /// <summary>
    /// cod. indirizzo per  pagamenti (delle ricevute bancarie)
    /// </summary>
    public int an_destpag { get; set; }

    /// <summary>
    /// cod. anagraf. generale  &lt;----
    /// </summary>
    public int an_codanag { get; set; }

    /// <summary>
    /// Professionista (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string an_profes { get; set; } = null!;

    /// <summary>
    /// Tipo sogg. iva (Normale, escL. da Iva11, Intracee, Extracee, Rsm, Dogana)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string an_tpsogiva { get; set; } = null!;

    /// <summary>
    /// Tipo soggetto : persona Fisica o Giuridica
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string an_persfg { get; set; } = null!;

    /// <summary>
    /// sesso (Maschio, Femmina, S=Persona giuridica)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string an_sesso { get; set; } = null!;

    /// <summary>
    /// Cognome distinto (solo PersFisiche)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? an_cognome { get; set; }

    /// <summary>
    /// Nome distinto (solo Pers.Fisiche)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? an_nome { get; set; }

    /// <summary>
    /// Cod. comune di nascita   (pers. fisiche)
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string? an_codcomn { get; set; }

    /// <summary>
    /// data nascita  (pers. fisiche)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? an_datnasc { get; set; }

    /// <summary>
    /// Città di nascita   (pers. fisiche)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? an_citnasc { get; set; }

    /// <summary>
    /// Provincia di nascita   (pers. fisiche)
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string? an_pronasc { get; set; }

    /// <summary>
    /// Stato di nascita    (pers. fisiche)
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? an_stanasc { get; set; }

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
}
