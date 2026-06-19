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
[Table("dwarehe")]
[Index("dw_anno2", Name = "dwarehe_dw_anno")]
[Index("dw_codpadre", Name = "dwarehe_dw_codart")]
[Index("dw_datmov2", Name = "dwarehe_dw_datmov")]
[Index("dw_datord", "dw_scenario", "codditt", Name = "dwarehe_dw_datord")]
[Index("dw_mese2", Name = "dwarehe_dw_mese")]
[Index("dw_rmotr", Name = "dwarehe_dw_motipork")]
[Index("dw_sceprogr", "codditt", Name = "dwarehe_dw_sceprogr")]
[Index("dw_motipork", Name = "dwarehe_dw_tipork")]
[Index("dw_codart", Name = "dwarehe_key10")]
[Index("dw_datmov", Name = "dwarehe_key11")]
[Index("dw_scenario", Name = "dwarehe_key12")]
[Index("dw_escomp", Name = "dwarehe_key14")]
[Index("dw_conto", Name = "dwarehe_key2")]
[Index("dw_codcage", Name = "dwarehe_key3")]
[Index("dw_tipork", Name = "dwarehe_key4")]
[Index("dw_anno", Name = "dwarehe_key5")]
[Index("dw_mese", Name = "dwarehe_key6")]
[Index("dw_commeca", Name = "dwarehe_key8")]
public partial class dwarehe
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public long dw_progr { get; set; }

    /// <summary>
    /// cod. scenario (per ora 1= vendite/acquisti/ordini/impegni 2=CRM-LEADS 3=CRM-OPPORT. 4=CRM-ATTIVITà 5=CRM-OFFERTE  7=CA 8=CG 9=CS1 10= RIGHEOF 11=scad 14=flussi fin.)
    /// </summary>
    public short dw_scenario { get; set; }

    /// <summary>
    /// tipo analisi (OBS) :  VEN=vendite/imp. clienti e altri mov. di mag/ord  sotto:facts LEA/OPP/ACT/OFF / COA /COG/CS1/MOF/SCA/FLF
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string dw_tipo { get; set; } = null!;

    /// <summary>
    /// Colli (rif. a unit.mis./confezione) VEN  (se MOF mo_colli)  (se SCA = giorni incasso/pagam. calcolati )  (se FLF = giorni incasso/pagam. calcolati )
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal dw_colli { get; set; }

    /// <summary>
    /// Quantita&apos; VEN (rif. ad u.m. principale articolo) (se CA:pa_quant) (se CS1 : acd_quant ) (se MOF : mo_quant)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal dw_quant { get; set; }

    /// <summary>
    /// Colli ordinati VEN (rif. a unit.mis./confezione)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal dw_colliordi { get; set; }

    /// <summary>
    /// Quantita&apos;  ordinata VEN (rif. ad u.m. principale articolo)  (se CS1 : acd_quantfa )
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal dw_quantordi { get; set; }

    /// <summary>
    /// Colli  fatturati VEN (rif. a unit.mis./confezione)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal dw_collifatt { get; set; }

    /// <summary>
    /// Quantita&apos; fatturata VEN (rif. ad u.m. principale articolo)  (se CA:pa_quantda)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal dw_quantfatt { get; set; }

    /// <summary>
    /// Valore riga  consegnato  VEN(solo per doc. di magazzino) (se CA:pa_importo) (se CG : pn_importo) (se CS1 : acd_valore )(se MOF :mo_valore)(se SCA = sc_importo)(se FLF = sc_importo)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal dw_valore { get; set; }

    /// <summary>
    /// Valore riga consegnato  in  valuta  VEN                                                             (se CG: pn_impval )
    /// </summary>
    [Column(TypeName = "money")]
    public decimal dw_valoreval { get; set; }

    /// <summary>
    /// valore consegnato a Prezzo listino  in euro VEN               (se CG: pn_imponib reso assoluto) (se MOF: prelist*qta)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal dw_valprelist { get; set; }

    /// <summary>
    /// valore ordinato (solo per ordini/impegni)  VEN                                                 (se CG : pn_dare)  (se CS1 : acd_valorefa )(se SCA = sc_importoda se sc_darave=D) (se FLF = sc_importoda se sc_darave=D)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal dw_valordi { get; set; }

    /// <summary>
    /// valore ordinato in valuta (solo epr ordini/impegni)  VEN                                   (se CG : pn_dareval)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal dw_valordival { get; set; }

    /// <summary>
    /// valore ordinato  a Prezzo listino  in euro VEN
    /// </summary>
    [Column(TypeName = "money")]
    public decimal dw_valordiprelist { get; set; }

    /// <summary>
    /// valore fatturato (solo A/D/N/J/K/...) VEN       (se CA:pa_importoda)                (se CG : pn_avere)(se SCA = sc_importoda se sc_darave = A)(se FLF = sc_importoda se sc_darave = A)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal dw_valfatt { get; set; }

    /// <summary>
    /// valore fatturato (solo A/D/N/J/K/...)  VEN in valuta                                          (se CG : pn_avereval)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal dw_valfattval { get; set; }

    /// <summary>
    /// valore fatturato (solo A/D/N/J/K/...)   a Prezzo listino VEN
    /// </summary>
    [Column(TypeName = "money")]
    public decimal dw_valfattprelist { get; set; }

    /// <summary>
    /// Importo Provv. 1.o agente su consegnato VEN    (se SCA = sc_importoda) (seFLF = sc_importoda)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal dw_vprovv { get; set; }

    /// <summary>
    /// Importo provv. 2.o agente su consegnato  VEN   (se SCA = numeri =sc_ importo * giorni di inc_pag_calc)(se FLF = numeri =sc_ importo * giorni di inc_pag_calc)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal dw_vprovv2 { get; set; }

    /// <summary>
    /// costo medio/ultimo/standard al momento dell&apos;ins. riga (già moltipl. per qta) su consegnato VEN (se MOF : mo_costo * mo_quant)
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal dw_costorel { get; set; }

    /// <summary>
    /// costo medio/ultimo/standard al momento dell&apos;ins. riga (già moltipl. per qta) su fatturato VEN :.... sotto dimensioni---------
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
    /// cod. cliente/fornitore (op cod. lead, opp. cod. opport o cod. cract) (se CA:pa_controp-&gt;anagra)  (se CG : pn-conto-&gt;anagra)  (se CS1 : op_codlead )(se SCA = sc-conto)(se FLF = sc-conto)
    /// </summary>
    public int dw_conto { get; set; }

    /// <summary>
    /// cod. destinazione 1
    /// </summary>
    public int dw_coddest { get; set; }

    /// <summary>
    /// cod. destinazione 2 (se FLF: scadenec.sc_progr)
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
    /// cod. agente (se FLF: sc_codcage)
    /// </summary>
    public short dw_codcage { get; set; }

    /// <summary>
    /// cod. agente 2
    /// </summary>
    public short dw_codcage2 { get; set; }

    /// <summary>
    /// data doc (per gli ordini data cons. o data ordine a seconda dell&apos;opzione) (da testmag/testord) (se CG : pn_datreg ) (se CS1 : ac_dataesec )(se SCA = sc_datsca)(se FLF = sc_datprevip)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime dw_datmov { get; set; }

    /// <summary>
    /// Anno                            (se SCA = di sc_datsca) (se FLF = di sc_datprevip)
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
    /// Serie documento (o serie offerta) (se SCA = sc_alfpar)(se FLF = sc_alfpar)
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string dw_serie { get; set; } = null!;

    /// <summary>
    /// Numero documento (o num. offerta)  (se CG : pn_numreg) (se CS1 : acd_codattc)(se SCA = sc_numpar)(se FLF = sc_numpar)
    /// </summary>
    public int dw_numdoc { get; set; }

    /// <summary>
    /// riga doc (movamg) (o n. vers. se testoff)  (se CG : pn_riga) (se CS1 : acd_riga )(se SCA = sc_numrata)(se FLF = sc_numrata)
    /// </summary>
    public int dw_riga { get; set; }

    /// <summary>
    /// Cod. magazzino (keymag)  (se FLF: sc_codstpg)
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
    /// Tipo Stampa/omaggi/sc.merce (se FLF: sc_darave)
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
    public int dw_contocontr { get; set; }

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
    /// Data ini. compet. econ. (in futuro...)  (se CG : pn_datini) (SCA: sc_datreg, filtro per estrazione/cancellazione)(FLF: sc_datreg, filtro per estrazione/cancellazione)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime dw_datini { get; set; }

    /// <summary>
    /// Data fine compet. econ.  (in futuro...) (se CG : pn_datfin) (se FLF: sc_datsca)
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
    /// cod. lav. (movmag/movord) (se FLF: sc_codbanc)
    /// </summary>
    public short dw_codlavo { get; set; }

    /// <summary>
    /// cod. pagamento (testmag) (se FLF: sc_codpaga)
    /// </summary>
    public short dw_codpaga { get; set; }

    /// <summary>
    /// Quantita&apos;  calc. 1 (es n.f. kg) : fact (non usato al momento)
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
    /// anno collezione (anche zero) (TCO) (se SCA = sc_annpar)(se FLF = sc_annpar)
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
    /// integrativo  (N/S) CA  ( se CG : pn_integr) (se SCA = sc_integr) (se FLF = sc_integr)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string dw_integr { get; set; } = null!;

    /// <summary>
    /// tipo ore manodopera CA (se FLF: sc_origine)
    /// </summary>
    [StringLength(3)]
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
    /// Quantita&apos; budget (solo se 1-VEN)  VEN
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal dw_qtabudg { get; set; }

    /// <summary>
    /// Valore  budget (solo se 1-VEN) VEN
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
    /// Importo Provv. 1.o agente su fatturato VEN
    /// </summary>
    [Column(TypeName = "money")]
    public decimal dw_vprovvf { get; set; }

    /// <summary>
    /// Importo provv. 2.o agente su fatturato VEN
    /// </summary>
    [Column(TypeName = "money")]
    public decimal dw_vprovvf2 { get; set; }

    /// <summary>
    /// Importo Provv. 1.o agente su ordinato VEN
    /// </summary>
    [Column(TypeName = "money")]
    public decimal dw_vprovvo { get; set; }

    /// <summary>
    /// Importo provv. 2.o agente su ordinato VEN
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
    /// riga ordine  (solo per analisi rif. ordine) solo per i rk scenario 1 &apos;---- fin qui 14
    /// </summary>
    public int dw_rmoriga { get; set; }

    /// <summary>
    /// tipo rk ordine (solo per analisi rif. ordine cli/for aperto) solo per i rk scenario 1
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string dw_ramotr { get; set; } = null!;

    /// <summary>
    /// anno ordine (solo per analisi rif. ordine cli/for aperto) solo per i rk scenario 1
    /// </summary>
    public short dw_ramoan { get; set; }

    /// <summary>
    /// Serie ordine (solo per analisi rif. ordine cli/for aperto) solo per i rk scenario 1
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string dw_ramose { get; set; } = null!;

    /// <summary>
    /// Numero ordine  (solo per analisi rif. ordine cli/for aperto) solo per i rk scenario 1
    /// </summary>
    public int dw_ramonum { get; set; }

    /// <summary>
    /// riga ordine  (solo per analisi rif. ordine cli/for aperto) solo per i rk scenario 1------ Sotto NUOVI FACTS :
    /// </summary>
    public int dw_ramoriga { get; set; }

    /// <summary>
    /// Importo valore consegnat 1.o agente  o VEN
    /// </summary>
    [Column(TypeName = "money")]
    public decimal dw_agevalore1 { get; set; }

    /// <summary>
    /// Importo valore consegnat 2.o agente  o VEN
    /// </summary>
    [Column(TypeName = "money")]
    public decimal dw_agevalore2 { get; set; }

    /// <summary>
    /// Importo valore fatturato 1.o agente  o VEN
    /// </summary>
    [Column(TypeName = "money")]
    public decimal dw_agevalfatt1 { get; set; }

    /// <summary>
    /// Importo valore fatturato 2.o agente  o VEN
    /// </summary>
    [Column(TypeName = "money")]
    public decimal dw_agevalfatt2 { get; set; }

    /// <summary>
    /// Importo valore ordinat 1.o agente  o VEN
    /// </summary>
    [Column(TypeName = "money")]
    public decimal dw_agevalordi1 { get; set; }

    /// <summary>
    /// Importo valore ordinat 2.o agente  o VEN
    /// </summary>
    [Column(TypeName = "money")]
    public decimal dw_agevalordi2 { get; set; }

    /// <summary>
    /// Colli  ACQ  &apos;---  da qui ACQ
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal dw_acqcolli { get; set; }

    /// <summary>
    /// Quantita&apos; ACQ
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal dw_acqquant { get; set; }

    /// <summary>
    /// Colli ordinati ACQ
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal dw_acqcolliordi { get; set; }

    /// <summary>
    /// Quantita&apos;  ordinata ACQ
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal dw_acqquantordi { get; set; }

    /// <summary>
    /// Colli  fatturati ACQ
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal dw_acqcollifatt { get; set; }

    /// <summary>
    /// Quantita&apos; fatturata ACQ
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal dw_acqquantfatt { get; set; }

    /// <summary>
    /// Valore riga  consegnato  ACQ
    /// </summary>
    [Column(TypeName = "money")]
    public decimal dw_acqvalore { get; set; }

    /// <summary>
    /// Valore riga consegnato  in  valuta  ACQ
    /// </summary>
    [Column(TypeName = "money")]
    public decimal dw_acqvaloreval { get; set; }

    /// <summary>
    /// valore consegnato a Prezzo listino  in euro ACQ
    /// </summary>
    [Column(TypeName = "money")]
    public decimal dw_acqvalprelist { get; set; }

    /// <summary>
    /// valore ordinato  ACQ
    /// </summary>
    [Column(TypeName = "money")]
    public decimal dw_acqvalordi { get; set; }

    /// <summary>
    /// valore ordinato in valuta   ACQ
    /// </summary>
    [Column(TypeName = "money")]
    public decimal dw_acqvalordival { get; set; }

    /// <summary>
    /// valore ordinato  a Prezzo listino  in euro ACQ
    /// </summary>
    [Column(TypeName = "money")]
    public decimal dw_acqvalordiprelist { get; set; }

    /// <summary>
    /// valore fatturato ACQN
    /// </summary>
    [Column(TypeName = "money")]
    public decimal dw_acqvalfatt { get; set; }

    /// <summary>
    /// valore fatturato    in valuta ACQ
    /// </summary>
    [Column(TypeName = "money")]
    public decimal dw_acqvalfattval { get; set; }

    /// <summary>
    /// valore fatturato   a Prezzo listino ACQ
    /// </summary>
    [Column(TypeName = "money")]
    public decimal dw_acqvalfattprelist { get; set; }

    /// <summary>
    /// Valore cons LAV ACQ
    /// </summary>
    [Column(TypeName = "money")]
    public decimal dw_acqlavvalore { get; set; }

    /// <summary>
    /// Valore cons valuta LAV ACQ
    /// </summary>
    [Column(TypeName = "money")]
    public decimal dw_acqlavvaloreval { get; set; }

    /// <summary>
    /// Valore cons prz list LAV ACQ
    /// </summary>
    [Column(TypeName = "money")]
    public decimal dw_acqlavvalprelist { get; set; }

    /// <summary>
    /// Valore ordi  LAV ACQ
    /// </summary>
    [Column(TypeName = "money")]
    public decimal dw_acqlavvalordi { get; set; }

    /// <summary>
    /// Valore ordi valuta LAV ACQ
    /// </summary>
    [Column(TypeName = "money")]
    public decimal dw_acqlavvalordival { get; set; }

    /// <summary>
    /// Valore ordi prz list LAV ACQ
    /// </summary>
    [Column(TypeName = "money")]
    public decimal dw_acqlavvalordiprelist { get; set; }

    /// <summary>
    /// Valore fatt LAV ACQ
    /// </summary>
    [Column(TypeName = "money")]
    public decimal dw_acqlavvalfatt { get; set; }

    /// <summary>
    /// Valore fatt valuta LAV ACQ
    /// </summary>
    [Column(TypeName = "money")]
    public decimal dw_acqlavvalfattval { get; set; }

    /// <summary>
    /// Valore fatt prz list LAV ACQ
    /// </summary>
    [Column(TypeName = "money")]
    public decimal dw_acqlavvalfattprelist { get; set; }

    /// <summary>
    /// Colli    SCP &apos;---------- da qui SCP
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal dw_scpcolli { get; set; }

    /// <summary>
    /// Quantita&apos; SCP
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal dw_scpquant { get; set; }

    /// <summary>
    /// Colli ordinati SCP
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal dw_scpcolliordi { get; set; }

    /// <summary>
    /// Quantita&apos;  ordinata SCP
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal dw_scpquantordi { get; set; }

    /// <summary>
    /// Valore riga  consegnato  SCP
    /// </summary>
    [Column(TypeName = "money")]
    public decimal dw_scpvalore { get; set; }

    /// <summary>
    /// valore consegnato a Prezzo listino  in euro SCP
    /// </summary>
    [Column(TypeName = "money")]
    public decimal dw_scpvalprelist { get; set; }

    /// <summary>
    /// valore ordinato SCP
    /// </summary>
    [Column(TypeName = "money")]
    public decimal dw_scpvalordi { get; set; }

    /// <summary>
    /// valore ordinato  a Prezzo listino  in euro SCP
    /// </summary>
    [Column(TypeName = "money")]
    public decimal dw_scpvalordiprelist { get; set; }

    /// <summary>
    /// costo del consegnato SCP
    /// </summary>
    [Column(TypeName = "money")]
    public decimal dw_scpcostorel { get; set; }

    /// <summary>
    /// Colli       CRP  &apos;---- da qui CRP
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal dw_crpcolli { get; set; }

    /// <summary>
    /// Quantita&apos; CRP
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal dw_crpquant { get; set; }

    /// <summary>
    /// Colli ordinati CRP
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal dw_crpcolliordi { get; set; }

    /// <summary>
    /// Quantita&apos;  ordinata CRP
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal dw_crpquantordi { get; set; }

    /// <summary>
    /// Colli  fatturati CRP
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal dw_crpcollifatt { get; set; }

    /// <summary>
    /// Quantita&apos; fatturata CRP
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal dw_crpquantfatt { get; set; }

    /// <summary>
    /// Valore riga  consegnato CRP
    /// </summary>
    [Column(TypeName = "money")]
    public decimal dw_crpvalore { get; set; }

    /// <summary>
    /// Valore riga consegnato  in  valuta  CRP
    /// </summary>
    [Column(TypeName = "money")]
    public decimal dw_crpvaloreval { get; set; }

    /// <summary>
    /// valore consegnato a Prezzo listino  in euro CRP
    /// </summary>
    [Column(TypeName = "money")]
    public decimal dw_crpvalprelist { get; set; }

    /// <summary>
    /// valore ordinato  CRP
    /// </summary>
    [Column(TypeName = "money")]
    public decimal dw_crpvalordi { get; set; }

    /// <summary>
    /// valore ordinato in valuta   CRP
    /// </summary>
    [Column(TypeName = "money")]
    public decimal dw_crpvalordival { get; set; }

    /// <summary>
    /// valore ordinato  a Prezzo listino  in euro CRP
    /// </summary>
    [Column(TypeName = "money")]
    public decimal dw_crpvalordiprelist { get; set; }

    /// <summary>
    /// valore fatturato CRP
    /// </summary>
    [Column(TypeName = "money")]
    public decimal dw_crpvalfatt { get; set; }

    /// <summary>
    /// valore fatturato    in valuta CRP
    /// </summary>
    [Column(TypeName = "money")]
    public decimal dw_crpvalfattval { get; set; }

    /// <summary>
    /// valore fatturato   a Prezzo listino CRP
    /// </summary>
    [Column(TypeName = "money")]
    public decimal dw_crpvalfattprelist { get; set; }

    /// <summary>
    /// Valore cons LAV CRP
    /// </summary>
    [Column(TypeName = "money")]
    public decimal dw_crplavvalore { get; set; }

    /// <summary>
    /// Valore cons valuta LAVCRP
    /// </summary>
    [Column(TypeName = "money")]
    public decimal dw_crplavvaloreval { get; set; }

    /// <summary>
    /// Valore cons prz list LAV CRP
    /// </summary>
    [Column(TypeName = "money")]
    public decimal dw_crplavvalprelist { get; set; }

    /// <summary>
    /// Valore ordi  LAV CRP
    /// </summary>
    [Column(TypeName = "money")]
    public decimal dw_crplavvalordi { get; set; }

    /// <summary>
    /// Valore ordi valuta LAV CRP
    /// </summary>
    [Column(TypeName = "money")]
    public decimal dw_crplavvalordival { get; set; }

    /// <summary>
    /// Valore ordi prz list LAV CRP
    /// </summary>
    [Column(TypeName = "money")]
    public decimal dw_crplavvalordiprelist { get; set; }

    /// <summary>
    /// Valore fatt LAV CRP
    /// </summary>
    [Column(TypeName = "money")]
    public decimal dw_crplavvalfatt { get; set; }

    /// <summary>
    /// Valore fatt valuta LAV CRP
    /// </summary>
    [Column(TypeName = "money")]
    public decimal dw_crplavvalfattval { get; set; }

    /// <summary>
    /// Valore fatt prz list LAV CRP
    /// </summary>
    [Column(TypeName = "money")]
    public decimal dw_crplavvalfattprelist { get; set; }

    /// <summary>
    /// Colli    ASC altri scarichi  &apos;---------- da qui ASC
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal dw_asccolli { get; set; }

    /// <summary>
    /// Quantita&apos; ASC
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal dw_ascquant { get; set; }

    /// <summary>
    /// Colli ordinati ASC
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal dw_asccolliordi { get; set; }

    /// <summary>
    /// Quantita&apos;  ordinata ASC
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal dw_ascquantordi { get; set; }

    /// <summary>
    /// Valore riga  consegnato ASC
    /// </summary>
    [Column(TypeName = "money")]
    public decimal dw_ascvalore { get; set; }

    /// <summary>
    /// valore consegnato a Prezzo listino  in euroASC
    /// </summary>
    [Column(TypeName = "money")]
    public decimal dw_ascvalprelist { get; set; }

    /// <summary>
    /// valore ordinato ASC
    /// </summary>
    [Column(TypeName = "money")]
    public decimal dw_ascvalordi { get; set; }

    /// <summary>
    /// valore ordinato  a Prezzo listino  in euro ASC
    /// </summary>
    [Column(TypeName = "money")]
    public decimal dw_ascvalordiprelist { get; set; }

    /// <summary>
    /// costo del consegnato ASC
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal dw_asccostorel { get; set; }

    /// <summary>
    /// Colli    ACA altri carichi &apos;---------- da qui ACA
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal dw_acacolli { get; set; }

    /// <summary>
    /// Quantita&apos; ACA
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal dw_acaquant { get; set; }

    /// <summary>
    /// Colli ordinati ACA ??
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal dw_acacolliordi { get; set; }

    /// <summary>
    /// Quantita&apos;  ordinata ACA ??
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal dw_acaquantordi { get; set; }

    /// <summary>
    /// Valore riga  consegnatoACA
    /// </summary>
    [Column(TypeName = "money")]
    public decimal dw_acavalore { get; set; }

    /// <summary>
    /// valore consegnato a Prezzo listino  in euro ACA
    /// </summary>
    [Column(TypeName = "money")]
    public decimal dw_acavalprelist { get; set; }

    /// <summary>
    /// valore ordinato ACA ??
    /// </summary>
    [Column(TypeName = "money")]
    public decimal dw_acavalordi { get; set; }

    /// <summary>
    /// valore ordinato  a Prezzo listino  in euro ACA
    /// </summary>
    [Column(TypeName = "money")]
    public decimal dw_acavalordiprelist { get; set; }

    /// <summary>
    /// progressivo (id numerico del folgio di excel, o della tabella aggiuntiva da leggere, associato alla ditta/scenario) (se zero, vuol dire che il rk è estratto dal db di business)
    /// </summary>
    public int dw_sceprogr { get; set; }

    /// <summary>
    /// identificativo del record di priana2 ( CADC)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal dw_idpriana2 { get; set; }

    /// <summary>
    /// id riga registrazione CADC
    /// </summary>
    public int dw_idrigarg { get; set; }

    /// <summary>
    /// cod. wbs (DIM) CADC
    /// </summary>
    public int dw_idwbs { get; set; }

    /// <summary>
    /// cod. divisione (DIM) CADC
    /// </summary>
    public short dw_coddivi { get; set; }

    /// <summary>
    /// Codice stabilimento/fil/negozio (DIM) CADC, usato anche nello scenario 1 per GPV
    /// </summary>
    public int dw_codstab { get; set; }

    /// <summary>
    /// id riga di contropartita (stessa registrazione) CADC
    /// </summary>
    public int dw_idrigacontrop { get; set; }

    /// <summary>
    /// cod cliente (DIM ) CADC
    /// </summary>
    public int dw_codcli { get; set; }

    /// <summary>
    /// GPV: codice pagamento 2
    /// </summary>
    public short dw_codpaga2 { get; set; }

    /// <summary>
    /// GPV: codice tessera
    /// </summary>
    public int dw_codtes { get; set; }

    /// <summary>
    /// GPV: codice promozione 1
    /// </summary>
    public int dw_codrepr1 { get; set; }

    /// <summary>
    /// GPV: codice promozione 2
    /// </summary>
    public int dw_codrepr2 { get; set; }

    /// <summary>
    /// GPV: codice promozione 3
    /// </summary>
    public int dw_codrepr3 { get; set; }

    /// <summary>
    /// GPV: codice promozione 4
    /// </summary>
    public int dw_codrepr4 { get; set; }

    /// <summary>
    /// GPV: codice promozione 5
    /// </summary>
    public int dw_codrepr5 { get; set; }

    /// <summary>
    /// GPV: codice promozione 6
    /// </summary>
    public int dw_codrepr6 { get; set; }

    /// <summary>
    /// GPV: codice punto cassa di riga
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string dw_codrepc { get; set; } = null!;

    /// <summary>
    /// GPV: operatore di riga
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string dw_opnome { get; set; } = null!;

    /// <summary>
    /// GPV: codice promozione 1
    /// </summary>
    public int dw_codrepr1out { get; set; }

    /// <summary>
    /// GPV: codice promozione 2
    /// </summary>
    public int dw_codrepr2out { get; set; }

    /// <summary>
    /// GPV: codice promozione 3
    /// </summary>
    public int dw_codrepr3out { get; set; }

    /// <summary>
    /// GPV: codice promozione 4
    /// </summary>
    public int dw_codrepr4out { get; set; }

    /// <summary>
    /// GPV: codice promozione 5
    /// </summary>
    public int dw_codrepr5out { get; set; }

    /// <summary>
    /// GPV: codice promozione 6
    /// </summary>
    public int dw_codrepr6out { get; set; }

    /// <summary>
    /// Tipo Riga Documento (&apos;N&apos; = Normale)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string dw_tiporiga { get; set; } = null!;

    /// <summary>
    /// Valore riga  consegnato  VEN(solo per doc. di magazzino) (se CA:pa_importo) (se CG : pn_importo) (se CS1 : acd_valore )(se MOF :mo_valore)(se SCA = sc_importo)(se FLF = sc_importo) al netto di promozioni differite
    /// </summary>
    [Column(TypeName = "money")]
    public decimal dw_valorediff { get; set; }

    /// <summary>
    /// valore fatturato (solo A/D/N/J/K/...) VEN       (se CA:pa_importoda)                (se CG : pn_avere)(se SCA = sc_importoda se sc_darave = A)(se FLF = sc_importoda se sc_darave = A)  al netto di promozioni differite
    /// </summary>
    [Column(TypeName = "money")]
    public decimal dw_valfattdiff { get; set; }

    /// <summary>
    /// Importo Provv. 1.o agente su consegnato VEN    (se SCA = sc_importoda) (seFLF = sc_importoda)  al netto di promozioni differite
    /// </summary>
    [Column(TypeName = "money")]
    public decimal dw_vprovvdiff { get; set; }

    /// <summary>
    /// Importo provv. 2.o agente su consegnato  VEN   (se SCA = numeri =sc_ importo * giorni di inc_pag_calc)(se FLF = numeri =sc_ importo * giorni di inc_pag_calc)  al netto di promozioni differite
    /// </summary>
    [Column(TypeName = "money")]
    public decimal dw_vprovv2diff { get; set; }

    /// <summary>
    /// Importo Provv. 1.o agente su fatturato VEN  al netto di promozioni differite
    /// </summary>
    [Column(TypeName = "money")]
    public decimal dw_vprovvfdiff { get; set; }

    /// <summary>
    /// Importo provv. 2.o agente su fatturato VEN  al netto di promozioni differite
    /// </summary>
    [Column(TypeName = "money")]
    public decimal dw_vprovvf2diff { get; set; }

    /// <summary>
    /// valore consegnato ACQN al netto di promozioni differite
    /// </summary>
    [Column(TypeName = "money")]
    public decimal dw_acqvalorediff { get; set; }

    /// <summary>
    /// valore fatturato ACQN  al netto di promozioni differite
    /// </summary>
    [Column(TypeName = "money")]
    public decimal dw_acqvalfattdiff { get; set; }

    /// <summary>
    /// cod. tabella scala taglie (TCO)
    /// </summary>
    public short dw_codtagl { get; set; }

    /// <summary>
    /// Dest. 1.a  taglia
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string dw_destagl { get; set; } = null!;

    /// <summary>
    /// cod. agente 4
    /// </summary>
    public short dw_codcage3 { get; set; }

    /// <summary>
    /// cod. agente 4
    /// </summary>
    public short dw_codcage4 { get; set; }

    /// <summary>
    /// cod. agente 5
    /// </summary>
    public short dw_codcage5 { get; set; }

    /// <summary>
    /// Importo valore consegnat 3.o agente  o VEN
    /// </summary>
    [Column(TypeName = "money")]
    public decimal dw_agevalore3 { get; set; }

    /// <summary>
    /// Importo valore consegnat 4.o agente  o VEN
    /// </summary>
    [Column(TypeName = "money")]
    public decimal dw_agevalore4 { get; set; }

    /// <summary>
    /// Importo valore consegnat 5.o agente  o VEN
    /// </summary>
    [Column(TypeName = "money")]
    public decimal dw_agevalore5 { get; set; }

    /// <summary>
    /// Importo valore fatturato 3.o agente  o VEN
    /// </summary>
    [Column(TypeName = "money")]
    public decimal dw_agevalfatt3 { get; set; }

    /// <summary>
    /// Importo valore fatturato 4.o agente  o VEN
    /// </summary>
    [Column(TypeName = "money")]
    public decimal dw_agevalfatt4 { get; set; }

    /// <summary>
    /// Importo valore fatturato 5.o agente  o VEN
    /// </summary>
    [Column(TypeName = "money")]
    public decimal dw_agevalfatt5 { get; set; }

    /// <summary>
    /// Importo valore ordinat 3.o agente  o VEN
    /// </summary>
    [Column(TypeName = "money")]
    public decimal dw_agevalordi3 { get; set; }

    /// <summary>
    /// Importo valore ordinat 4.o agente  o VEN
    /// </summary>
    [Column(TypeName = "money")]
    public decimal dw_agevalordi4 { get; set; }

    /// <summary>
    /// Importo valore ordinat 5.o agente  o VEN
    /// </summary>
    [Column(TypeName = "money")]
    public decimal dw_agevalordi5 { get; set; }

    /// <summary>
    /// Importo provv. 3.o agente su consegnato     (se SCA = numeri =sc_ importo * giorni di inc_pag_calc)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal dw_vprovv3 { get; set; }

    /// <summary>
    /// Importo provv. 4.o agente su consegnato     (se SCA = numeri =sc_ importo * giorni di inc_pag_calc)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal dw_vprovv4 { get; set; }

    /// <summary>
    /// Importo provv. 5.o agente su consegnato     (se SCA = numeri =sc_ importo * giorni di inc_pag_calc)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal dw_vprovv5 { get; set; }

    /// <summary>
    /// Importo provv. 3.o agente su ordinato
    /// </summary>
    [Column(TypeName = "money")]
    public decimal dw_vprovvo3 { get; set; }

    /// <summary>
    /// Importo provv. 4.o agente su ordinato
    /// </summary>
    [Column(TypeName = "money")]
    public decimal dw_vprovvo4 { get; set; }

    /// <summary>
    /// Importo provv. 5.o agente su ordinato
    /// </summary>
    [Column(TypeName = "money")]
    public decimal dw_vprovvo5 { get; set; }

    /// <summary>
    /// Importo provv. 3.o agente su consegnato  VEN   (se SCA = numeri =sc_ importo * giorni di inc_pag_calc)(se FLF = numeri =sc_ importo * giorni di inc_pag_calc)  al netto di promozioni differite
    /// </summary>
    [Column(TypeName = "money")]
    public decimal dw_vprovv3diff { get; set; }

    /// <summary>
    /// Importo provv. 4.o agente su consegnato  VEN   (se SCA = numeri =sc_ importo * giorni di inc_pag_calc)(se FLF = numeri =sc_ importo * giorni di inc_pag_calc)  al netto di promozioni differite
    /// </summary>
    [Column(TypeName = "money")]
    public decimal dw_vprovv4diff { get; set; }

    /// <summary>
    /// Importo provv. 5.o agente su consegnato  VEN   (se SCA = numeri =sc_ importo * giorni di inc_pag_calc)(se FLF = numeri =sc_ importo * giorni di inc_pag_calc)  al netto di promozioni differite
    /// </summary>
    [Column(TypeName = "money")]
    public decimal dw_vprovv5diff { get; set; }

    /// <summary>
    /// Importo provv. 3.o agente su fatturato VEN  al netto di promozioni differite
    /// </summary>
    [Column(TypeName = "money")]
    public decimal dw_vprovvf3diff { get; set; }

    /// <summary>
    /// Importo provv. 4.o agente su fatturato VEN  al netto di promozioni differite
    /// </summary>
    [Column(TypeName = "money")]
    public decimal dw_vprovvf4diff { get; set; }

    /// <summary>
    /// Importo provv. 5.o agente su fatturato VEN  al netto di promozioni differite
    /// </summary>
    [Column(TypeName = "money")]
    public decimal dw_vprovvf5diff { get; set; }

    /// <summary>
    /// Importo provv. 3.o agente su fatturato VEN
    /// </summary>
    [Column(TypeName = "money")]
    public decimal dw_vprovvf3 { get; set; }

    /// <summary>
    /// Importo provv. 4.o agente su fatturato VEN
    /// </summary>
    [Column(TypeName = "money")]
    public decimal dw_vprovvf4 { get; set; }

    /// <summary>
    /// Importo provv. 5.o agente su fatturato VEN
    /// </summary>
    [Column(TypeName = "money")]
    public decimal dw_vprovvf5 { get; set; }

    /// <summary>
    /// Modello documento
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string? dw_modellidoc { get; set; }

    /// <summary>
    /// Codice Linea (C.A.) (non usato)
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string dw_codcfamart { get; set; } = null!;

    /// <summary>
    /// Causale annullamento
    /// </summary>
    public short dw_codcaua { get; set; }
}
