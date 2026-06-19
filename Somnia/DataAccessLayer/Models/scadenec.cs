using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Scadenze ed effetti (attivi e passivi)
/// </summary>
[PrimaryKey("sc_progr", "codditt")]
[Table("scadenec")]
public partial class scadenec
{
    /// <summary>
    /// cod ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// progressivo (attribuito da bus)
    /// </summary>
    [Key]
    public int sc_progr { get; set; }

    /// <summary>
    /// origine: X=manuale-previsionali, O=ordini, R=impegni, B=ddt em da fatt, M=ddt ric da fatt., Z=prop. d’ordine, A=fatt attive da contab., L=fatture passive da contab, S=da contratti CS
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string sc_origine { get; set; } = null!;

    /// <summary>
    /// Codice conto &apos;  richiesto sempre (da anagra , C/F/S  ricerche zoom su S)
    /// </summary>
    public int sc_conto { get; set; }

    /// <summary>
    /// tipo rk del docuemnto/partita (per estrazione da ddt, ordini, ecc) ****
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string sc_tiporkpar { get; set; } = null!;

    /// <summary>
    /// Anno partita (o ddt, ordine, ecc)
    /// </summary>
    public short sc_annpar { get; set; }

    /// <summary>
    /// Serie partita(o ddt, ordine, ecc)
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string sc_alfpar { get; set; } = null!;

    /// <summary>
    /// Numero (o ddt, ordine, ecc)
    /// </summary>
    public int sc_numpar { get; set; }

    /// <summary>
    /// Numero rata
    /// </summary>
    public short sc_numrata { get; set; }

    /// <summary>
    /// Data scadenza
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime sc_datsca { get; set; }

    /// <summary>
    /// Causale -&gt; tabcauc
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
    /// Importo (in negativo se e  in Avere)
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
    public DateTime sc_datdoc { get; set; }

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
    /// Cod. Pagamento (puo essere anche zero)
    /// </summary>
    public short sc_codpaga { get; set; }

    /// <summary>
    /// cod sottotipo pag &apos;da qui net 2012 / 17 deve esserci
    /// </summary>
    public short sc_codstpg { get; set; }

    /// <summary>
    /// Tipo pagamento deve esserci
    /// </summary>
    public short sc_tippaga { get; set; }

    /// <summary>
    /// Codice Ns. Banca per incasso/pagamento -&gt; tabbanc
    /// </summary>
    public short sc_codbanc { get; set; }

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
    /// Cod. Contropartita (cod. cliente  per RB in portafoglio) (NASCOSTO)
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
    /// Cod. destinazione  (se diverso)
    /// </summary>
    public int sc_coddest { get; set; }

    /// <summary>
    /// autorizzato il pagamento) (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string sc_fldis { get; set; } = null!;

    /// <summary>
    /// Pagato/incassato (S/N) (scadenza aperta o chiusa) NON GEST
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string sc_flsaldato { get; set; } = null!;

    /// <summary>
    /// Data registrazione incasso/pagamento NON GEST
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? sc_dtsaldato { get; set; }

    /// <summary>
    /// Num registrazione incasso/pagamento NON GEST
    /// </summary>
    public int sc_rgsaldato { get; set; }

    /// <summary>
    /// Reg. di pn.  integrativa
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string sc_integr { get; set; } = null!;

    /// <summary>
    /// Data ultimo aggiornamento
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime sc_ultagg { get; set; }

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
    /// Cod. nota autorizzativa -&gt; tabnaut
    /// </summary>
    public short sc_codnaut { get; set; }

    /// <summary>
    /// descr note per autorizzazione (no da tabnaut)
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? sc_desnotaut { get; set; }

    /// <summary>
    /// Data prevista incasso/pagamento
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime sc_dtprevip { get; set; }

    /// <summary>
    /// Flag &apos;data prevista bloccata&apos; S=si , N=no=ricalcola
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string sc_fldatprbl { get; set; } = null!;

    /// <summary>
    /// Data scadenza originaria (serve per il calcolo  del tempo medio di ritardo inca/pagamento, dopo una ripianificazione della scadenza)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? sc_datscadorig { get; set; }

    /// <summary>
    /// id di ordlist, per i rk estratti dal le proposte d&apos;ordine
    /// </summary>
    public int sc_olprogr { get; set; }

    public int sc_codincdiff { get; set; }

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
    /// Data Consegna Ordine/Impegno
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime sc_datcons { get; set; }

    /// <summary>
    /// Cod. voce finanziaria
    /// </summary>
    [StringLength(6)]
    [Unicode(false)]
    public string sc_codvfde { get; set; } = null!;

    /// <summary>
    /// Cod. voce finanziaria DSCR
    /// </summary>
    public short sc_coddcvd { get; set; }
}
