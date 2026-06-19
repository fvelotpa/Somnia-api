using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Dati datawarehouse
/// </summary>
[PrimaryKey("dw_progr", "codditt")]
[Table("dwareh")]
[Index("dw_anno2", Name = "dwareh_dw_anno")]
[Index("dw_codpadre", Name = "dwareh_dw_codart")]
[Index("dw_datmov2", Name = "dwareh_dw_datmov")]
[Index("dw_mese2", Name = "dwareh_dw_mese")]
[Index("dw_rmotr", Name = "dwareh_dw_motipork")]
[Index("dw_motipork", Name = "dwareh_dw_tipork")]
[Index("dw_codart", Name = "dwareh_key10")]
[Index("dw_datmov", Name = "dwareh_key11")]
[Index("dw_scenario", Name = "dwareh_key12")]
[Index("dw_origca", Name = "dwareh_key13")]
[Index("dw_escomp", Name = "dwareh_key14")]
[Index("dw_conto", Name = "dwareh_key2")]
[Index("dw_codcage", Name = "dwareh_key3")]
[Index("dw_tipork", Name = "dwareh_key4")]
[Index("dw_anno", Name = "dwareh_key5")]
[Index("dw_mese", Name = "dwareh_key6")]
[Index("dw_commeca", Name = "dwareh_key8")]
public partial class dwareh
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int dw_progr { get; set; }

    /// <summary>
    /// cod. scenario (per ora 1= vendite/acquisti/ordini/impegni 2=CRM-LEADS 3=CRM-OPPORT. 4=CRM-ATTIVITà 5=CRM-OFFERTE  7=CA 8=CG 9=CS1 10= RIGHEOF 11=scad)
    /// </summary>
    public short dw_scenario { get; set; }

    /// <summary>
    /// tipo analisi  : ACQ acquisti/ord forn VEN=vendite/imp. clienti  SCP=scarichi prod =consumi/imp.prod.  CRP=carichi produizione/ord. prod  : sotto:facts LEA/OPP/ACT/OFF / COA /COG/CS1/MOF/SCA
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string dw_tipo { get; set; } = null!;

    /// <summary>
    /// Colli (rif. a unit.mis./confezione)  (se MOF mo_colli)  (se SCA = giorni incasso/pagam. calcolati )
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal dw_colli { get; set; }

    /// <summary>
    /// Quantita&apos;  (rif. ad u.m. principale articolo) (se CA:pa_quant) (se CS1 : acd_quant ) (se MOF : mo_quant)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal dw_quant { get; set; }

    /// <summary>
    /// Colli ordinati (rif. a unit.mis./confezione)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal dw_colliordi { get; set; }

    /// <summary>
    /// Quantita&apos;  ordinata (rif. ad u.m. principale articolo)  (se CS1 : acd_quantfa )
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal dw_quantordi { get; set; }

    /// <summary>
    /// Colli  fatturati (rif. a unit.mis./confezione)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal dw_collifatt { get; set; }

    /// <summary>
    /// Quantita&apos; fatturata  (rif. ad u.m. principale articolo)  (se CA:pa_quantda)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal dw_quantfatt { get; set; }

    /// <summary>
    /// Valore riga  consegnato (solo per doc. di magazzino) (se CA:pa_importo) (se CG : pn_importo) (se CS1 : acd_valore )(se MOF :mo_valore)(se SCA = sc_importo)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal dw_valore { get; set; }

    /// <summary>
    /// Valore riga consegnato  in  valuta                                                               (se CG: pn_impval )
    /// </summary>
    [Column(TypeName = "money")]
    public decimal dw_valoreval { get; set; }

    /// <summary>
    /// valore consegnato a Prezzo listino (per ora non usato) in euro                 (se CG: pn_imponib reso assoluto) (se MOF: prelist*qta)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal dw_valprelist { get; set; }

    /// <summary>
    /// valore ordinato (solo per ordini/impegni)                                                   (se CG : pn_dare)  (se CS1 : acd_valorefa )(se SCA = sc_importoda se sc_darave=D)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal dw_valordi { get; set; }

    /// <summary>
    /// valore ordinato in valuta (solo epr ordini/impegni)                                     (se CG : pn_dareval)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal dw_valordival { get; set; }

    /// <summary>
    /// valore ordinato  a Prezzo listino (per ora non usato) in euro
    /// </summary>
    [Column(TypeName = "money")]
    public decimal dw_valordiprelist { get; set; }

    /// <summary>
    /// valore fatturato (solo A/D/N/J/K/...)  (se CA:pa_importoda)                     (se CG : pn_avere)(se SCA = sc_importoda se sc_darave = A)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal dw_valfatt { get; set; }

    /// <summary>
    /// valore fatturato (solo A/D/N/J/K/...)  in valuta                                          (se CG : pn_avereval)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal dw_valfattval { get; set; }

    /// <summary>
    /// valore fatturato (solo A/D/N/J/K/...)   a Prezzo listino (per ora non usato) in euro
    /// </summary>
    [Column(TypeName = "money")]
    public decimal dw_valfattprelist { get; set; }

    /// <summary>
    /// Importo Provv. 1.o agente su consegnato     (se SCA = sc_importoda)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal dw_vprovv { get; set; }

    /// <summary>
    /// Importo provv. 2.o agente su consegnato     (se SCA = numeri =sc_ importo * giorni di inc_pag_calc)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal dw_vprovv2 { get; set; }

    /// <summary>
    /// costo medio/ultimo/standard al momento dell&apos;ins. riga (già moltipl. per qta) su consegnato (se MOF : mo_costo * mo_quant)
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal dw_costorel { get; set; }

    /// <summary>
    /// costo medio/ultimo/standard al momento dell&apos;ins. riga (già moltipl. per qta) su fatturato :.... sotto dimensioni---------
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal dw_costorelf { get; set; }

    /// <summary>
    /// tipo rk testmag/testord (!=testoff)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string dw_tipork { get; set; } = null!;

    /// <summary>
    /// cod. cliente/fornitore (op cod. lead, opp. cod. opport o cod. cract) (se CA:pa_controp-&gt;anagra)  (se CG : pn-conto-&gt;anagra)  (se CS1 : op_codlead )(se SCA = sc-conto)
    /// </summary>
    public int dw_conto { get; set; }

    /// <summary>
    /// cod. destinazione 1
    /// </summary>
    public int dw_coddest { get; set; }

    /// <summary>
    /// cod. destinazione 2
    /// </summary>
    public int dw_coddest2 { get; set; }

    /// <summary>
    /// tipo bf
    /// </summary>
    public short dw_tipobf { get; set; }

    /// <summary>
    /// cod. valuta
    /// </summary>
    public short dw_codvalu { get; set; }

    /// <summary>
    /// cod. agente
    /// </summary>
    public short dw_codcage { get; set; }

    /// <summary>
    /// cod. agente 2
    /// </summary>
    public short dw_codcage2 { get; set; }

    /// <summary>
    /// data doc (per gli ordini data cons. o data ordine a seconda dell&apos;opzione) (da testmag/testord) (se CG : pn_datreg ) (se CS1 : ac_dataesec )(se SCA = sc_datsca)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime dw_datmov { get; set; }

    /// <summary>
    /// Anno                            (se SCA = di sc_datsca)
    /// </summary>
    public short dw_anno { get; set; }

    /// <summary>
    /// mese (1-12)
    /// </summary>
    public short dw_mese { get; set; }

    /// <summary>
    /// giorno (1-31)
    /// </summary>
    public short dw_giorno { get; set; }

    /// <summary>
    /// Serie documento (o serie offerta) (se SCA = sc_alfpar)
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string dw_serie { get; set; } = null!;

    /// <summary>
    /// Numero documento (o num. offerta)  (se CG : pn_numreg) (se CS1 : acd_codattc)(se SCA = sc_numpar)
    /// </summary>
    public int dw_numdoc { get; set; }

    /// <summary>
    /// riga doc (movamg) (o n. vers. se testoff)  (se CG : pn_riga) (se CS1 : acd_riga )(se SCA = sc_numrata)
    /// </summary>
    public int dw_riga { get; set; }

    /// <summary>
    /// Cod. magazzino (keymag)
    /// </summary>
    public short dw_magaz { get; set; }

    /// <summary>
    /// Cod. Causale Magaz. (keymag)
    /// </summary>
    public short dw_causale { get; set; }

    /// <summary>
    /// Codice Articolo                                                                        (se CS1 : op_codart )
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string dw_codart { get; set; } = null!;

    /// <summary>
    /// Unita&apos; di misura/Confezione      (se SCA = decodifica di tipo pag : TR/RB/RD/CO/BB )
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string dw_unmis { get; set; } = null!;

    /// <summary>
    /// Descrizione articolo/riga documento
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? dw_descr { get; set; }

    /// <summary>
    /// Cod. Contropartita vend/acq.
    /// </summary>
    public short dw_controp { get; set; }

    /// <summary>
    /// Tipo Stampa/omaggi/sc.merce
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string dw_stasino { get; set; } = null!;

    /// <summary>
    /// Codice Linea (C.A.) (non usato)
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string dw_codcfam { get; set; } = null!;

    /// <summary>
    /// Commessa di C.A.
    /// </summary>
    public int dw_commeca { get; set; }

    /// <summary>
    /// Subcommessa di C.A.
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string dw_subcommeca { get; set; } = null!;

    /// <summary>
    /// Numero di lotto
    /// </summary>
    public int dw_lotto { get; set; }

    /// <summary>
    /// Codice Conto di Contropartita (C.A.) (per ora no) (se CA : pa_conto -&gt; anagca)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal dw_contocontr { get; set; }

    /// <summary>
    /// Codice Centro (C.A.) (per ora no)
    /// </summary>
    public int dw_codcena { get; set; }

    /// <summary>
    /// Un. misura principale
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string dw_ump { get; set; } = null!;

    /// <summary>
    /// Per qta prezzo
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal dw_perqta { get; set; }

    /// <summary>
    /// Data ini. compet. econ. (in futuro...)  (se CG : pn_datini) (SCA: sc_datreg, filtro per estrazione/cancellazione)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime dw_datini { get; set; }

    /// <summary>
    /// Data fine compet. econ.  (in futuro...) (se CG : pn_datfin)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime dw_datfin { get; set; }

    /// <summary>
    /// Un. Mis. prezzo (in futuro)
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string dw_umprz { get; set; } = null!;

    /// <summary>
    /// fase
    /// </summary>
    public short dw_fase { get; set; }

    /// <summary>
    /// cod. lav. (movmag/movord)
    /// </summary>
    public short dw_codlavo { get; set; }

    /// <summary>
    /// cod. pagamento (testmag)
    /// </summary>
    public short dw_codpaga { get; set; }

    /// <summary>
    /// Quantita&apos;  calc. 1 (es n.f. kg) : fact
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal dw_quantc1 { get; set; }

    /// <summary>
    /// Quantita&apos;  calc. 1 (es n.f. crt) : fact
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal dw_quantc2 { get; set; }

    /// <summary>
    /// Quantita&apos;  ordinata calcolata 1 : fact
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal dw_quantorc1 { get; set; }

    /// <summary>
    /// Quantita&apos;  ordinata calcolata 2 : fact
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal dw_quantorc2 { get; set; }

    /// <summary>
    /// Quantita&apos;  fatturata calcolata 1 : fact
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal dw_quantfac1 { get; set; }

    /// <summary>
    /// Quantita&apos;  fatturata calcolata 2 : fact
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal dw_quantfac2 { get; set; }

    /// <summary>
    /// semestre (1-2)
    /// </summary>
    public short dw_sem { get; set; }

    /// <summary>
    /// quadrimestre (1-3)
    /// </summary>
    public short dw_quad { get; set; }

    /// <summary>
    /// trimestre (1-4)
    /// </summary>
    public short dw_trim { get; set; }

    /// <summary>
    /// settimana (1-52)
    /// </summary>
    public short dw_settim { get; set; }

    /// <summary>
    /// giorno della settimana (desrizone estesa) es. &apos;lunedì&apos;
    /// </summary>
    [StringLength(15)]
    [Unicode(false)]
    public string dw_giosett { get; set; } = null!;

    /// <summary>
    /// per delete in rielaborazioni; è di solito datdoc/datreg o corrispondente;   per ordini/impegni è sempre la  data ordine (td_datord) :  (se CS1 : ac_dataesec )
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? dw_datord { get; set; }

    /// <summary>
    /// Codice Articolo del padre (per i consumi, cioè Y di movord e U di movmag)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string dw_codpadre { get; set; } = null!;

    /// <summary>
    /// cod. tipo promozione (campagne) da movmag/movord (tabtpro)
    /// </summary>
    public short dw_codtpro { get; set; }

    /// <summary>
    /// anno collezione (anche zero) (TCO) (se SCA = sc_annpar)
    /// </summary>
    public short dw_annotco { get; set; }

    /// <summary>
    /// cod. stagione (TCO)
    /// </summary>
    public short dw_codstag { get; set; }

    /// <summary>
    /// riga movoff (scenario MOF)
    /// </summary>
    public int dw_rigaoff { get; set; }

    /// <summary>
    /// op. incaricato (da crm) uso futuro
    /// </summary>
    public int dw_opinc { get; set; }

    /// <summary>
    /// esercizio contabile (CA) (se CG : pn_escomp )
    /// </summary>
    public short dw_escomp { get; set; }

    /// <summary>
    /// cod. operaio CA
    /// </summary>
    public short dw_codcope { get; set; }

    /// <summary>
    /// cod. mastro CA
    /// </summary>
    public int dw_codmaca { get; set; }

    /// <summary>
    /// origine CA - uso futuro (C/A/M/O)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string dw_origca { get; set; } = null!;

    /// <summary>
    /// integrativo  (N/S) CA  ( se CG : pn_integr) (se SCA = sc_integr)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string dw_integr { get; set; } = null!;

    /// <summary>
    /// tipo ore manodopera CA
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string dw_tipore { get; set; } = null!;

    /// <summary>
    /// liv. ribaltamento CA
    /// </summary>
    public short dw_livrib { get; set; }

    /// <summary>
    /// dare/avere (D/A) CA  (se CG : pn_darave ) &apos;-- fin qui rel 12
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string dw_darave { get; set; } = null!;

    /// <summary>
    /// Quantita&apos; budget (solo se 1-VEN)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal dw_qtabudg { get; set; }

    /// <summary>
    /// Valore  budget (solo se 1-VEN)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal dw_valbudg { get; set; }

    /// <summary>
    /// data 2  (in righe ordini la data 2 è la data dell&apos;ordine; se movmag è datdoc come data 1, se opportun. data chiusura, se attività data prevista, se offerta data chius./evas offerta, se CA data iniz. c.)  (se CG : pn_datini ) (se CS1:op_datchiu)(se SCA=inc
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime dw_datmov2 { get; set; }

    /// <summary>
    /// Anno 2  (se SCA = anno della data saldato, cioe dell&apos;incasso)
    /// </summary>
    public short dw_anno2 { get; set; }

    /// <summary>
    /// mese (1-12) 2
    /// </summary>
    public short dw_mese2 { get; set; }

    /// <summary>
    /// giorno (1-31) 2
    /// </summary>
    public short dw_giorno2 { get; set; }

    /// <summary>
    /// semestre (1-2) 2
    /// </summary>
    public short dw_sem2 { get; set; }

    /// <summary>
    /// quadrimestre (1-3) 2
    /// </summary>
    public short dw_quad2 { get; set; }

    /// <summary>
    /// trimestre (1-4) 2
    /// </summary>
    public short dw_trim2 { get; set; }

    /// <summary>
    /// settimana (1-52) 2
    /// </summary>
    public short dw_settim2 { get; set; }

    /// <summary>
    /// giorno della settimana (desrizone estesa) es. &apos;lunedì&apos;  della 2.a data
    /// </summary>
    [StringLength(15)]
    [Unicode(false)]
    public string dw_giosett2 { get; set; } = null!;

    /// <summary>
    /// tipo rk ordine (solo per join con movord) solo per i rk scenario 1 di tipo ordini/impegni
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string dw_motipork { get; set; } = null!;

    /// <summary>
    /// anno ordine (solo per join con movord) solo per i rk scenario 1 di tipo ordini/impegni
    /// </summary>
    public short dw_moanno { get; set; }

    /// <summary>
    /// Serie ordine (solo per join con movord) solo per i rk scenario 1 di tipo ordini/impegni
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string dw_moserie { get; set; } = null!;

    /// <summary>
    /// Numero ordine  (solo per join con movord) solo per i rk scenario 1 di tipo ordini/impegni
    /// </summary>
    public int dw_monumord { get; set; }

    /// <summary>
    /// riga ordine  (solo per join con movord) solo per i rk scenario 1 di tipo ordini/impegni
    /// </summary>
    public int dw_moriga { get; set; }

    /// <summary>
    /// Importo Provv. 1.o agente su fatturato
    /// </summary>
    [Column(TypeName = "money")]
    public decimal dw_vprovvf { get; set; }

    /// <summary>
    /// Importo provv. 2.o agente su fatturato
    /// </summary>
    [Column(TypeName = "money")]
    public decimal dw_vprovvf2 { get; set; }

    /// <summary>
    /// Importo Provv. 1.o agente su ordinato
    /// </summary>
    [Column(TypeName = "money")]
    public decimal dw_vprovvo { get; set; }

    /// <summary>
    /// Importo provv. 2.o agente su ordinato
    /// </summary>
    [Column(TypeName = "money")]
    public decimal dw_vprovvo2 { get; set; }

    /// <summary>
    /// tipo rk ordine (solo per analisi rif. ordine) solo per i rk scenario 1
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string dw_rmotr { get; set; } = null!;

    /// <summary>
    /// anno ordine (solo per analisi rif. ordine) solo per i rk scenario 1
    /// </summary>
    public short dw_rmoan { get; set; }

    /// <summary>
    /// Serie ordine (solo per analisi rif. ordine) solo per i rk scenario 1
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string dw_rmose { get; set; } = null!;

    /// <summary>
    /// Numero ordine  (solo per analisi rif. ordine) solo per i rk scenario 1
    /// </summary>
    public int dw_rmonum { get; set; }

    /// <summary>
    /// riga ordine  (solo per analisi rif. ordine) solo per i rk scenario 1
    /// </summary>
    public int dw_rmoriga { get; set; }
}
