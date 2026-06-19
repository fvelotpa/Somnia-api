using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "sc_conto", "sc_annpar", "sc_alfpar", "sc_numpar", "sc_numrata", "sc_integr", "codditt")]
[Table("TSCADEN")]
public partial class TSCADEN
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    [Key]
    public int sc_conto { get; set; }

    [Key]
    public short sc_annpar { get; set; }

    [Key]
    [StringLength(3)]
    [Unicode(false)]
    public string sc_alfpar { get; set; } = null!;

    [Key]
    public int sc_numpar { get; set; }

    [Key]
    public short sc_numrata { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? sc_datsca { get; set; }

    public short sc_causale { get; set; }

    [StringLength(255)]
    [Unicode(false)]
    public string? sc_descr { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string sc_darave { get; set; } = null!;

    [Column(TypeName = "money")]
    public decimal sc_importo { get; set; }

    [Column(TypeName = "money")]
    public decimal sc_importoda { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? sc_datdoc { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string sc_alfdoc { get; set; } = null!;

    public int sc_numdoc { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string sc_insolu { get; set; } = null!;

    public short sc_codpaga { get; set; }

    public short sc_tippaga { get; set; }

    public short sc_codbanc { get; set; }

    public short sc_sollec { get; set; }

    public short sc_codvalu { get; set; }

    [Column(TypeName = "money")]
    public decimal sc_impval { get; set; }

    [Column(TypeName = "money")]
    public decimal sc_impvalda { get; set; }

    public short sc_codcage { get; set; }

    public int sc_abi { get; set; }

    public int sc_cab { get; set; }

    [StringLength(70)]
    [Unicode(false)]
    public string? sc_numcc { get; set; }

    public int sc_controp { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal sc_cambio { get; set; }

    /// <summary>
    /// importo fattura originaria (da effetti)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal sc_impfat { get; set; }

    /// <summary>
    /// se scad. a saldo o in conto (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? sc_salcon { get; set; }

    /// <summary>
    /// nome banca (rif. abi)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? sc_banc1 { get; set; }

    /// <summary>
    /// nome filiale
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? sc_banc2 { get; set; }

    /// <summary>
    /// stampato (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string sc_flsta { get; set; } = null!;

    /// <summary>
    /// presentato (autorizzato il pagamento) (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string sc_fldis { get; set; } = null!;

    /// <summary>
    /// pagato/incassato (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string sc_flsaldato { get; set; } = null!;

    /// <summary>
    /// data distinta/autorizzaz.
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? sc_dtdist { get; set; }

    /// <summary>
    /// Nome operatore autorizz. a pagare/emiss. distinta
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? sc_opdist { get; set; }

    /// <summary>
    /// data incasso/pagamento
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? sc_dtsaldato { get; set; }

    /// <summary>
    /// cod. destinazione (se div. da sc_conto)
    /// </summary>
    public int sc_coddest { get; set; }

    /// <summary>
    /// importo bolli su r.b.
    /// </summary>
    [Column(TypeName = "money")]
    public decimal sc_bolli { get; set; }

    /// <summary>
    /// imposto spese insoluto (da addebitare)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal sc_speins { get; set; }

    /// <summary>
    /// anno del n. effetto
    /// </summary>
    public short sc_anneff { get; set; }

    /// <summary>
    /// num. effetto
    /// </summary>
    public int sc_numeff { get; set; }

    /// <summary>
    /// anno distinta
    /// </summary>
    public short sc_anndist { get; set; }

    /// <summary>
    /// num. distinta
    /// </summary>
    public int sc_numdist { get; set; }

    /// <summary>
    /// data registraz. contabile in prinot
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? sc_datreg { get; set; }

    /// <summary>
    /// num. registraz. contabile in prinot
    /// </summary>
    public int sc_numreg { get; set; }

    /// <summary>
    /// num reg. incasso/pagamento
    /// </summary>
    public int sc_rgsaldato { get; set; }

    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string sc_integr { get; set; } = null!;

    /// <summary>
    /// Numero di protocollo
    /// </summary>
    public int sc_numprot { get; set; }

    /// <summary>
    /// Data ultimo aggiornamento
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime sc_ultagg { get; set; }

    /// <summary>
    /// Causale blocco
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
    /// desc. conto
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? sc_descr1 { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? sc_descauc { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? sc_despaga { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? sc_desbanc { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? sc_descage { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? sc_descontrop { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? sc_desdest { get; set; }

    [StringLength(40)]
    [Unicode(false)]
    public string? sc_descomme { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? sc_desvalu { get; set; }

    /// <summary>
    /// nuovo cambio (usato solo da PNSC per evitare un unbound)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal sc_cambionew { get; set; }

    /// <summary>
    /// nuovo importoda  (usato solo da PNSC per evitare un unbound)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal sc_impdanew { get; set; }

    /// <summary>
    /// diff di cambio (usato solo da PNSC per evitare un unbound)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal sc_cambiodiff { get; set; }

    /// <summary>
    /// alfa (serie) protocollo
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string sc_alfpro { get; set; } = null!;

    /// <summary>
    /// genera nota accredito S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string sc_gennac { get; set; } = null!;

    /// <summary>
    /// importo abbuono,  con segno (positivo=abb.pass negat=abb.attivo)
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
    /// Tipo CSV (bonifici esteri)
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
    /// Data scadenza originaria (nelle rate di reimissione)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? sc_datscadorig { get; set; }

    /// <summary>
    /// collegamento a tabella INCDIFF per ABPD
    /// </summary>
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
}
