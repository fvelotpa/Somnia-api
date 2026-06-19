using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Comanda Retail (Righe)
/// </summary>
[PrimaryKey("codditt", "mc_numcom", "mc_riga")]
[Table("movcom")]
[Index("mc_ornum", "mc_oranno", "mc_orserie", "mc_ortipo", "mc_orriga", Name = "movcom_i250_1")]
[Index("mc_codart", "codditt", Name = "movcom_key10")]
[Index("mc_commeca", Name = "movcom_key8")]
public partial class movcom
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Num. comanda
    /// </summary>
    [Key]
    public int mc_numcom { get; set; }

    /// <summary>
    /// Riga documento
    /// </summary>
    [Key]
    public int mc_riga { get; set; }

    /// <summary>
    /// Tipo Documento
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mc_tipork { get; set; } = null!;

    /// <summary>
    /// Anno
    /// </summary>
    public short mc_anno { get; set; }

    /// <summary>
    /// Serie documento
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string mc_serie { get; set; } = null!;

    /// <summary>
    /// Cod. magazzino
    /// </summary>
    public short mc_magaz { get; set; }

    /// <summary>
    /// Cod. 2.o magazzino
    /// </summary>
    public short mc_magaz2 { get; set; }

    /// <summary>
    /// Cod. Causale Magaz.
    /// </summary>
    public short mc_causale { get; set; }

    /// <summary>
    /// Cod. 2.a cuasale di magaz.
    /// </summary>
    public short mc_causale2 { get; set; }

    /// <summary>
    /// Codice Articolo
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string mc_codart { get; set; } = null!;

    /// <summary>
    /// Unita&apos; di misura/Confezione
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string mc_unmis { get; set; } = null!;

    /// <summary>
    /// Descrizione articolo/riga documento
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? mc_descr { get; set; }

    /// <summary>
    /// Colli (rif. a unit.mis./confezione)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mc_colli { get; set; }

    /// <summary>
    /// Quantita&apos;  (rif. ad u.m. principale articolo)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mc_quant { get; set; }

    /// <summary>
    /// Prezzo (di fatturazione) in lire iva esclusa
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal mc_prezzo { get; set; }

    /// <summary>
    /// 1.o sconto
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mc_scont1 { get; set; }

    /// <summary>
    /// 2.o sconto
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mc_scont2 { get; set; }

    /// <summary>
    /// 3.o sconto
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mc_scont3 { get; set; }

    /// <summary>
    /// Codice Iva
    /// </summary>
    public short mc_codiva { get; set; }

    /// <summary>
    /// Prezzo in lire-euro iva compresa
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal mc_preziva { get; set; }

    /// <summary>
    /// Cod. Contropartita vend/acq.
    /// </summary>
    public short mc_controp { get; set; }

    /// <summary>
    /// Perc. provvigioni
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mc_provv { get; set; }

    /// <summary>
    /// provv. a valore &apos; &apos; = N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mc_flstat { get; set; } = null!;

    /// <summary>
    /// Tipo Documento ordine impegno
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? mc_ortipo { get; set; }

    /// <summary>
    /// Anno Ordine/impegno
    /// </summary>
    public short mc_oranno { get; set; }

    /// <summary>
    /// Serie Ordine/impegno
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? mc_orserie { get; set; }

    /// <summary>
    /// Numero Ordine/Impegno
    /// </summary>
    public int mc_ornum { get; set; }

    /// <summary>
    /// Riga Ordine/impegno
    /// </summary>
    public int mc_orriga { get; set; }

    /// <summary>
    /// barcode
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? mc_matric { get; set; }

    /// <summary>
    /// Matricola
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string mc_nmatric { get; set; } = null!;

    /// <summary>
    /// Tipo Stampa/omaggi/sc.merce N=non stampare S/blank=stampa M=sconto merce, O=omaggio impon. P=omaggio imp+iva,   X=sconto merce NC
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mc_stasino { get; set; } = null!;

    /// <summary>
    /// Prezzo listino
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal mc_prelist { get; set; }

    /// <summary>
    /// Codice Nomenclatura combinata (Intrastat)
    /// </summary>
    [StringLength(10)]
    [Unicode(false)]
    public string? mc_codnomc { get; set; }

    /// <summary>
    /// Massa in Kg. (Intrastat)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mc_massakg { get; set; }

    /// <summary>
    /// Massa in un.mis. alternativa (intrastat)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mc_massaum2 { get; set; }

    /// <summary>
    /// Valore statistico (intrastat)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mc_valstat { get; set; }

    /// <summary>
    /// Provincia di origine (intrastat)
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string? mc_proorig { get; set; }

    /// <summary>
    /// Perc. 2.a provvigione
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mc_provv2 { get; set; }

    /// <summary>
    /// Percentuale valore statistico (Intrastat)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mc_percvst { get; set; }

    /// <summary>
    /// Codice Linea (C.A.)
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string mc_codcfam { get; set; } = null!;

    /// <summary>
    /// Commessa di C.A.
    /// </summary>
    public int mc_commeca { get; set; }

    /// <summary>
    /// Subcommessa di C.A.
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string mc_subcommeca { get; set; } = null!;

    /// <summary>
    /// Valore magazzino (prezzo * qta - sconti, tranne che per c/lav dove prezzo=prz lavoraz.)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mc_valore { get; set; }

    /// <summary>
    /// Quantita&apos; disimpegno
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mc_qtadisimp { get; set; }

    /// <summary>
    /// Colli disimpegno
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mc_coldisimp { get; set; }

    /// <summary>
    /// valore della merce disimpegnata
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mc_valdisimp { get; set; }

    /// <summary>
    /// Numero di lotto
    /// </summary>
    public int mc_lotto { get; set; }

    /// <summary>
    /// Codice Conto di Contropartita (C.A.)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mc_contocontr { get; set; }

    /// <summary>
    /// Codice Centro (C.A.)
    /// </summary>
    public int mc_codcena { get; set; }

    /// <summary>
    /// Descrizione articolo (estensione)
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? mc_desint { get; set; }

    /// <summary>
    /// Importo Provv. 1.o agente
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mc_vprovv { get; set; }

    /// <summary>
    /// Importo provv. 2.o agente
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mc_vprovv2 { get; set; }

    /// <summary>
    /// Un. misura principale
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string mc_ump { get; set; } = null!;

    /// <summary>
    /// note
    /// </summary>
    [Unicode(false)]
    public string? mc_note { get; set; }

    public int mc_codclie { get; set; }

    /// <summary>
    /// Misura 1
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mc_misura1 { get; set; }

    /// <summary>
    /// Misura 2
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mc_misura2 { get; set; }

    /// <summary>
    /// Misura 3
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mc_misura3 { get; set; }

    /// <summary>
    /// Data ultimo agg. riga
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime mc_ultagg { get; set; }

    /// <summary>
    /// Per qta prezzo
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mc_perqta { get; set; }

    /// <summary>
    /// Flag kit (nessuno, anal. sintet, comp.anal, comp.sint)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mc_flkit { get; set; } = null!;

    /// <summary>
    /// Rif. alla riga del padre-kit
    /// </summary>
    public int mc_ktriga { get; set; }

    /// <summary>
    /// Data ini. compet. econ.
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime mc_datini { get; set; }

    /// <summary>
    /// Data fine compet. econ.
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime mc_datfin { get; set; }

    /// <summary>
    /// Sconto 4
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mc_scont4 { get; set; }

    /// <summary>
    /// Sconto 5
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mc_scont5 { get; set; }

    /// <summary>
    /// Sconto 6
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mc_scont6 { get; set; }

    /// <summary>
    /// Flag prz netto
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mc_flprznet { get; set; } = null!;

    /// <summary>
    /// Un. Mis. prezzo
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string mc_umprz { get; set; } = null!;

    /// <summary>
    /// Quant.per umprz
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mc_qtap { get; set; }

    /// <summary>
    /// Prezzo un. per umprz
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal mc_przp { get; set; }

    /// <summary>
    /// Prezzo un. per umprz iva compr.
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal mc_przpiva { get; set; }

    /// <summary>
    /// fase
    /// </summary>
    public short mc_fase { get; set; }

    /// <summary>
    /// ubic. dinamica
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string mc_ubicaz { get; set; } = null!;

    /// <summary>
    /// cod. tipo promozione (campagne)
    /// </summary>
    public short mc_codtpro { get; set; }

    /// <summary>
    /// Descr.  taglia del padre, come filtro (per i tipi U)
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string mc_tctaglia { get; set; } = null!;

    /// <summary>
    /// Indice taglia padre, come filtro (per i tipi U)
    /// </summary>
    public short mc_tcindtagl { get; set; }

    /// <summary>
    /// cod. divisione CA2
    /// </summary>
    public short mc_coddivi { get; set; }

    /// <summary>
    /// Sconto di promozione in %
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mc_scontp { get; set; }

    /// <summary>
    /// Sconto a valore forfettario (non unitario)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mc_scontv { get; set; }

    /// <summary>
    /// Codice Punto Cassa
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string mc_codrepc { get; set; } = null!;

    /// <summary>
    /// Nome operatore
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string mc_opnome { get; set; } = null!;

    /// <summary>
    /// Codice promozione 1
    /// </summary>
    public int mc_codrepr1 { get; set; }

    /// <summary>
    /// Codice promozione 2
    /// </summary>
    public int mc_codrepr2 { get; set; }

    /// <summary>
    /// Codice promozione 3
    /// </summary>
    public int mc_codrepr3 { get; set; }

    /// <summary>
    /// Codice promozione 4
    /// </summary>
    public int mc_codrepr4 { get; set; }

    /// <summary>
    /// Codice promozione 5
    /// </summary>
    public int mc_codrepr5 { get; set; }

    /// <summary>
    /// Codice promozione 6
    /// </summary>
    public int mc_codrepr6 { get; set; }

    /// <summary>
    /// Tipo Documento fatt. acconto
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? mc_actipo { get; set; }

    /// <summary>
    /// Anno fattura cconto
    /// </summary>
    public short mc_acanno { get; set; }

    /// <summary>
    /// Serie fattura acconto
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? mc_acserie { get; set; }

    /// <summary>
    /// Numero fattura acconto
    /// </summary>
    public int mc_acnum { get; set; }

    /// <summary>
    /// Data Consegna
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime mc_datcons { get; set; }

    /// <summary>
    /// Saldo/In Conto (S/C)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? mc_salcon { get; set; }

    /// <summary>
    /// Codice 1° promozione applicata sulla riga
    /// </summary>
    public int mc_codrepr1out { get; set; }

    /// <summary>
    /// Codice 2° promozione applicata sulla riga
    /// </summary>
    public int mc_codrepr2out { get; set; }

    /// <summary>
    /// Codice 3° promozione applicata sulla riga
    /// </summary>
    public int mc_codrepr3out { get; set; }

    /// <summary>
    /// Codice 4° promozione applicata sulla riga
    /// </summary>
    public int mc_codrepr4out { get; set; }

    /// <summary>
    /// Codice 5° promozione applicata sulla riga
    /// </summary>
    public int mc_codrepr5out { get; set; }

    /// <summary>
    /// Codice 6° promozione applicata sulla riga
    /// </summary>
    public int mc_codrepr6out { get; set; }

    /// <summary>
    /// Tipo Riga Documento (&apos;N&apos; = Normale)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mc_tiporiga { get; set; } = null!;

    /// <summary>
    /// Prezzo modificato a mano dall&apos;operatore
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mc_flprzmod { get; set; } = null!;

    /// <summary>
    /// Sconto 1 modificato a mano dall&apos;operatore
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mc_flsc1mod { get; set; } = null!;

    /// <summary>
    /// Sconto 2 modificato a mano dall&apos;operatore
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mc_flsc2mod { get; set; } = null!;

    /// <summary>
    /// Sconto 3 modificato a mano dall&apos;operatore
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mc_flsc3mod { get; set; } = null!;

    /// <summary>
    /// Sconto 4 modificato a mano dall&apos;operatore
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mc_flsc4mod { get; set; } = null!;

    /// <summary>
    /// Sconto 5 modificato a mano dall&apos;operatore
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mc_flsc5mod { get; set; } = null!;

    /// <summary>
    /// Sconto 6 modificato a mano dall&apos;operatore
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mc_flsc6mod { get; set; } = null!;

    /// <summary>
    /// Provvigione 1 modificata a mano dall&apos;operatore
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mc_flprov1mod { get; set; } = null!;

    /// <summary>
    /// Provvigione 2 modificata a mano dall&apos;operatore
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mc_flprov2mod { get; set; } = null!;

    /// <summary>
    /// Valore totale sconti a percentuale differiti
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mc_scpercdiff { get; set; }

    /// <summary>
    /// Valore totale provvigioni a percentuale differite agente 1
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mc_prov1percdiff { get; set; }

    /// <summary>
    /// Valore totale provvigioni a percentuale differite agente 2
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mc_prov2percdiff { get; set; }

    /// <summary>
    /// Commessa 2 (CA)
    /// </summary>
    public int mc_commeca2 { get; set; }

    /// <summary>
    /// Sottocommessa 2
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string mc_subcommeca2 { get; set; } = null!;

    /// <summary>
    /// ubic. dinamica 2
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string mc_ubicaz2 { get; set; } = null!;

    /// <summary>
    /// Importo provv. 3.o agente
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mc_vprovv3 { get; set; }

    /// <summary>
    /// Importo provv. 4.o agente
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mc_vprovv4 { get; set; }

    /// <summary>
    /// Importo provv. 5.o agente
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mc_vprovv5 { get; set; }

    /// <summary>
    /// Perc. 3.a provvigione
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mc_provv3 { get; set; }

    /// <summary>
    /// Perc. 4.a provvigione
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mc_provv4 { get; set; }

    /// <summary>
    /// Perc. 5.a provvigione
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mc_provv5 { get; set; }

    /// <summary>
    /// Provvigione 3 modificata a mano dall&apos;operatore
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mc_flprov3mod { get; set; } = null!;

    /// <summary>
    /// Provvigione 4 modificata a mano dall&apos;operatore
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mc_flprov4mod { get; set; } = null!;

    /// <summary>
    /// Provvigione 5 modificata a mano dall&apos;operatore
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mc_flprov5mod { get; set; } = null!;

    /// <summary>
    /// Valore totale provvigioni a percentuale differite agente 3
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mc_prov3percdiff { get; set; }

    /// <summary>
    /// Valore totale provvigioni a percentuale differite agente 4
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mc_prov4percdiff { get; set; }

    /// <summary>
    /// Valore totale provvigioni a percentuale differite agente 5
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mc_prov5percdiff { get; set; }

    /// <summary>
    /// Codice Agente 1
    /// </summary>
    public short mc_codagen { get; set; }

    /// <summary>
    /// Codice Agente 2
    /// </summary>
    public short mc_codagen2 { get; set; }

    /// <summary>
    /// Codice Agente 3
    /// </summary>
    public short mc_codagen3 { get; set; }

    /// <summary>
    /// Codice Agente 4
    /// </summary>
    public short mc_codagen4 { get; set; }

    /// <summary>
    /// Codice Agente 5
    /// </summary>
    public short mc_codagen5 { get; set; }

    /// <summary>
    /// Definisce se la provvigione dell&apos;Agente 1 è a Valore o a Perc. (&apos;S&apos; = Valore, &apos;N&apos; = Perc.)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mc_flprov1val { get; set; } = null!;

    /// <summary>
    /// Definisce se la provvigione dell&apos;Agente 2 è a Valore o a Perc. (&apos;S&apos; = Valore, &apos;N&apos; = Perc.)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mc_flprov2val { get; set; } = null!;

    /// <summary>
    /// Definisce se la provvigione dell&apos;Agente 3 è a Valore o a Perc. (&apos;S&apos; = Valore, &apos;N&apos; = Perc.)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mc_flprov3val { get; set; } = null!;

    /// <summary>
    /// Definisce se la provvigione dell&apos;Agente 4 è a Valore o a Perc. (&apos;S&apos; = Valore, &apos;N&apos; = Perc.)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mc_flprov4val { get; set; } = null!;

    /// <summary>
    /// Definisce se la provvigione dell&apos;Agente 5 è a Valore o a Perc. (&apos;S&apos; = Valore, &apos;N&apos; = Perc.)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mc_flprov5val { get; set; } = null!;

    /// <summary>
    /// Codice Iva originario della riga di acconto evaso
    /// </summary>
    public short mc_accodiva { get; set; }
}
