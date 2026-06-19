using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "tsk_commeca", "tsk_taskid")]
[Table("TTTASKS")]
public partial class TTTASK
{
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    /// <summary>
    /// N. Commessa
    /// </summary>
    [Key]
    public int tsk_commeca { get; set; }

    /// <summary>
    /// Num. progressivo task nella commessa
    /// </summary>
    [Key]
    public int tsk_taskid { get; set; }

    /// <summary>
    /// Cod. Capitolo
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string tsk_codcapi { get; set; } = null!;

    /// <summary>
    /// descr. capitolo
    /// </summary>
    [StringLength(80)]
    [Unicode(false)]
    public string? tsk_descapi { get; set; }

    /// <summary>
    /// Cod. target
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string tsk_codtarg { get; set; } = null!;

    /// <summary>
    /// Descr target
    /// </summary>
    [StringLength(80)]
    [Unicode(false)]
    public string? tsk_destarg { get; set; }

    /// <summary>
    /// cod. task padre per liv 2
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string tsk_codctap { get; set; } = null!;

    /// <summary>
    /// descrizione del task padre (per livello2)
    /// </summary>
    [StringLength(80)]
    [Unicode(false)]
    public string? tsk_desctap { get; set; }

    /// <summary>
    /// cod. task (per ident. voci di commessa)
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string tsk_codctas { get; set; } = null!;

    /// <summary>
    /// descrizione del task/voce di commessa
    /// </summary>
    [StringLength(80)]
    [Unicode(false)]
    public string? tsk_descr { get; set; }

    /// <summary>
    /// Posizione (per ordinamento righe in WBS)
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string tsk_posiz { get; set; } = null!;

    /// <summary>
    /// livello (0=capitolo 1 =target, 2=attività, 3 =sottoattività)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tsk_livello { get; set; } = null!;

    /// <summary>
    /// id. del task padre(cioè di livello superiore)
    /// </summary>
    public int tsk_uidpadre { get; set; }

    /// <summary>
    /// E&apos; una attività di riepilogo S/N (N=ultimo livello)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tsk_summary { get; set; } = null!;

    /// <summary>
    /// flag se preventivi a livello di gruppo (S/N) (solo per i  rk di liv 0 1 o 2)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tsk_prevgrup { get; set; } = null!;

    /// <summary>
    /// flag S/N livello programmazione date (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tsk_progdate { get; set; } = null!;

    /// <summary>
    /// data inizio (programmata=current)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tsk_startdate { get; set; }

    /// <summary>
    /// data fine (programmata=current)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tsk_finishdate { get; set; }

    /// <summary>
    /// data inizio effettivo (=actual)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tsk_actstart { get; set; }

    /// <summary>
    /// data fine effettivo (=actual)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tsk_actfinish { get; set; }

    /// <summary>
    /// data inizio previsto(=baseline)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tsk_basestart { get; set; }

    /// <summary>
    /// data fine previsto(=baseline)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tsk_basefinish { get; set; }

    /// <summary>
    /// data ora creazione/modifica record
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tsk_ultagg { get; set; }

    /// <summary>
    /// data ora creazione record
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tsk_datins { get; set; }

    /// <summary>
    /// Nome utente creatore del record
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? tsk_opnomeo { get; set; }

    /// <summary>
    /// Nome utente creatore/modificatore del record
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? tsk_opnome { get; set; }

    /// <summary>
    /// data scadenza dell&apos;attività
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tsk_deadline { get; set; }

    /// <summary>
    /// costo unit previsto (baseline)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tsk_basecostun { get; set; }

    /// <summary>
    /// prezzo unit previsto (baseline) (nel preventivo esterno)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tsk_baseprzun { get; set; }

    /// <summary>
    /// prezzo tot previsto (baseline) (nel preventivo esterno)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tsk_baseprz { get; set; }

    /// <summary>
    /// Lavoro (in minuti o qta) programmato(=current)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tsk_work { get; set; }

    /// <summary>
    /// Lavoro (in minuti o qta) effettivo (=actual)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tsk_actwork { get; set; }

    /// <summary>
    /// Lavoro (in minuti o qta)previsto (=baseline)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tsk_basework { get; set; }

    /// <summary>
    /// Lavoro (in minuti o qta) rimanente
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tsk_remwork { get; set; }

    /// <summary>
    /// quantità programmata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tsk_qta { get; set; }

    /// <summary>
    /// quantità effettiva evasa
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tsk_actqta { get; set; }

    /// <summary>
    /// quantità pevista
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tsk_baseqta { get; set; }

    /// <summary>
    /// quantità rimasta
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tsk_remqta { get; set; }

    /// <summary>
    /// Completato (evaso) C/S (come mo_flevas) S=si, N=no V=solo valore Q=solo qta
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tsk_flevas { get; set; } = null!;

    /// <summary>
    /// costo programmato
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tsk_cost { get; set; }

    /// <summary>
    /// costo effettivo (=actual) del lavoro eseguito (ACWP)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tsk_actcost { get; set; }

    /// <summary>
    /// costo previsto (baseline)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tsk_basecost { get; set; }

    /// <summary>
    /// costo rimanente ?
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tsk_remcost { get; set; }

    /// <summary>
    /// % di completamento del lavoro (?)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tsk_pctworkcomp { get; set; }

    /// <summary>
    /// Num preventivo (id dell&apos;attività di preventivazione)
    /// </summary>
    public int tsk_prevnum { get; set; }

    /// <summary>
    /// Num revisione preventivo
    /// </summary>
    public short tsk_prevrev { get; set; }

    /// <summary>
    /// id. variante
    /// </summary>
    public short tsk_varid { get; set; }

    /// <summary>
    /// Num progr ident. del  preventivo nella commessa
    /// </summary>
    public int tsk_progprev { get; set; }

    /// <summary>
    /// cod. fornitore (ove applicabile)
    /// </summary>
    public int tsk_codforn { get; set; }

    /// <summary>
    /// cod. interlocutore (=risorsa-contatto) incaricato ( tipo: risorsa)(può essere fornitore, operaio, persona dell&apos;ord. ecc)-&gt; progr. di organig
    /// </summary>
    public int tsk_codinca { get; set; }

    /// <summary>
    /// cod. interlocutore destinatario (sempre di organig)
    /// </summary>
    public int tsk_coddestin { get; set; }

    /// <summary>
    /// id del task successore
    /// </summary>
    public int tsk_success { get; set; }

    /// <summary>
    /// Relaz. col  task successore
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string tsk_relsucc { get; set; } = null!;

    /// <summary>
    /// Cod. tipo task ( inner join TABTTAS)
    /// </summary>
    public short tsk_codttas { get; set; }

    /// <summary>
    /// Cod. articolo
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tsk_codart { get; set; }

    /// <summary>
    /// Cod. lavorazione
    /// </summary>
    public short tsk_codlavo { get; set; }

    /// <summary>
    /// Conto di CA
    /// </summary>
    public int tsk_contoca { get; set; }

    /// <summary>
    /// Centro di lavoro (?)
    /// </summary>
    public short tsk_codcent { get; set; }

    /// <summary>
    /// Centro di CA
    /// </summary>
    public short tsk_codcena { get; set; }

    /// <summary>
    /// dare/avere di CA
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tsk_darave { get; set; } = null!;

    /// <summary>
    /// Cod. linea CA
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string tsk_codcfam { get; set; } = null!;

    /// <summary>
    /// Es. comp. CA
    /// </summary>
    public short tsk_escompca { get; set; }

    /// <summary>
    /// Un. misura qta
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string tsk_ump { get; set; } = null!;

    /// <summary>
    /// Un. misura lavoro (?)
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string tsk_umwork { get; set; } = null!;

    /// <summary>
    /// Data iniz. competenza
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tsk_datini { get; set; }

    /// <summary>
    /// Data fine competenza
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tsk_datfin { get; set; }

    /// <summary>
    /// data 1
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tsk_data1 { get; set; }

    /// <summary>
    /// data 2
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tsk_data2 { get; set; }

    /// <summary>
    /// data 3
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tsk_data3 { get; set; }

    /// <summary>
    /// data 4
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tsk_data4 { get; set; }

    /// <summary>
    /// data 4
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tsk_data5 { get; set; }

    /// <summary>
    /// stato riga (devi descr. stati)
    /// </summary>
    public short tsk_stato { get; set; }

    /// <summary>
    /// note (memo)
    /// </summary>
    [Unicode(false)]
    public string? tsk_note1 { get; set; }

    /// <summary>
    /// note (stringa 255 car)
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? tsk_note2 { get; set; }

    /// <summary>
    /// costo offerte fornitori (solo per approvv esterni e lav esterne)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tsk_offcost { get; set; }

    /// <summary>
    /// costo ordini fornitori (solo per approvv esterni e lav esterne)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tsk_ordcost { get; set; }

    /// <summary>
    /// Completato (evaso) C/S offerta fornitori/terzisti
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tsk_offflevas { get; set; } = null!;

    /// <summary>
    /// Completato (evaso) C/S ordini fornitori/terzisti
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tsk_ordflevas { get; set; } = null!;

    /// <summary>
    /// costo rimanente offerte ?
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tsk_offremcost { get; set; }

    /// <summary>
    /// costo rimanente ordini  ?
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tsk_ordremcost { get; set; }

    /// <summary>
    /// Tipo attività : 1=app. est.=forn.,  2=lav interna 3 = lav. Terzista 4=prelievo 5=appr. interno 6=sped cant 7=sped terz. 8=prel per lav interna 9=timesheet A=da CG 0=altro B=appr.mrp prod/cant C=appr.MRP sped.terz.
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tsk_tipotask { get; set; } = null!;

    /// <summary>
    /// tipo gest costi : 1=solo pianif 2=solo costo 3=costo e qta 4=costo e lavoro 5=costo,qta e lavoro
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tsk_gestcost { get; set; } = null!;

    /// <summary>
    /// Si considera materiale già consegnato sul cantiere? S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tsk_sulcant { get; set; } = null!;

    /// <summary>
    /// genera richiesta di acquisto ? S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tsk_genrda { get; set; } = null!;

    /// <summary>
    /// emessa richiesta di acquisto ? S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tsk_rdaem { get; set; } = null!;

    /// <summary>
    /// Riga di solo ricarico preventivazione ?N=no, S=solo prev, E=prev/cons T=totalizz., P=Parziale I=costi ind.
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tsk_ricprev { get; set; } = null!;

    /// <summary>
    /// Perc di ricarico sul totale parziale (preventivazione)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tsk_percpz { get; set; }

    /// <summary>
    /// Perc di ricarico sul totale progressivo  (preventivazione)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tsk_percpr { get; set; }

    /// <summary>
    /// Importo base per il calcolo (parziale o progressivo) del ricarico di preventivazione
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tsk_impbase { get; set; }

    /// <summary>
    /// Rilasciato (=ok per la spesa)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tsk_rilasciato { get; set; } = null!;

    /// <summary>
    /// cod. ruolo az. dell&apos;uente che può modificare questo record
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string tsk_codrumod { get; set; } = null!;

    [StringLength(50)]
    [Unicode(false)]
    public string? tsk_desforn { get; set; }

    [StringLength(51)]
    [Unicode(false)]
    public string? tsk_desinca { get; set; }

    [StringLength(51)]
    [Unicode(false)]
    public string? tsk_desdestin { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? tsk_desttas { get; set; }

    [StringLength(255)]
    [Unicode(false)]
    public string? tsk_desart { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? tsk_deslavo { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? tsk_descontoca { get; set; }

    [StringLength(40)]
    [Unicode(false)]
    public string? tsk_descent { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? tsk_descena { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? tsk_descfam { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? tsk_desdata1 { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? tsk_desdata2 { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? tsk_desdata3 { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? tsk_desdata4 { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? tsk_desdata5 { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? tsk_desrumod { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? tsk_desdeadl { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? tsk_desstart { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? tsk_desfinish { get; set; }

    /// <summary>
    /// per evitare displayvalue
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? tsk_desstato { get; set; }

    /// <summary>
    /// cod. Voce di listino preventivaz.
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string? tsk_codvcl { get; set; }

    /// <summary>
    /// Moltipl. prezzo/qta
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tsk_perqta { get; set; }

    /// <summary>
    /// riga editabile per quell&apos;utente (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tsk_editable { get; set; } = null!;

    /// <summary>
    /// posizione del capitolo (questo ed i successivi solo per le stampe..)
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string tsk_posiz0 { get; set; } = null!;

    /// <summary>
    /// uid del capitolo
    /// </summary>
    public int tsk_uid0 { get; set; }

    /// <summary>
    /// posizione del target
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string tsk_posiz1 { get; set; } = null!;

    /// <summary>
    /// uid del target
    /// </summary>
    public int tsk_uid1 { get; set; }

    /// <summary>
    /// posizione del task padre
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string tsk_posiz2 { get; set; } = null!;

    /// <summary>
    /// uid del task padre
    /// </summary>
    public int tsk_uid2 { get; set; }

    /// <summary>
    /// posizione del task (liv 3)
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string tsk_posiz3 { get; set; } = null!;

    /// <summary>
    /// uid del task
    /// </summary>
    public int tsk_uid3 { get; set; }

    /// <summary>
    /// Numero layout predefinito
    /// </summary>
    public short tsk_nlayout { get; set; }

    /// <summary>
    /// somma delle diff. accumulate sul lavoro
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tsk_diffwork { get; set; }

    /// <summary>
    /// somma delle diff. accumulate sulle qta
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tsk_diffqta { get; set; }

    /// <summary>
    /// somma delle diff. accumulate sul costo
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tsk_diffcost { get; set; }

    /// <summary>
    /// costo ordini programmato (somma ordini eseguito e ordini rimanenti)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tsk_ordcostprg { get; set; }

    /// <summary>
    /// somma delle diff. accumulate sul costo ordini
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tsk_orddiffcost { get; set; }

    /// <summary>
    /// costo offertei programmato (somma ordini eseguito e ordini rimanenti)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tsk_offcostprg { get; set; }

    /// <summary>
    /// somma delle diff. accumulate sul costo offerte
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tsk_offdiffcost { get; set; }

    /// <summary>
    /// totale costo programmato(max(ordinato, effettivo))
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tsk_totcost { get; set; }

    /// <summary>
    /// totale differenza costo (in relazione al campo prcedente)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tsk_totdiffcost { get; set; }

    /// <summary>
    /// quantità ordinata effettivamente
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tsk_ordqta { get; set; }

    /// <summary>
    /// quantità programmata su ordini
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tsk_ordqtaprg { get; set; }

    /// <summary>
    /// quantità ordinata differenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tsk_orddiffqta { get; set; }

    /// <summary>
    /// quantità rimasta da ordinare
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tsk_ordremqta { get; set; }

    /// <summary>
    /// lavoro  ordinata effettivamente
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tsk_ordwork { get; set; }

    /// <summary>
    /// lavoro  programmata su ordini
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tsk_ordworkprg { get; set; }

    /// <summary>
    /// lavoro  ordinata differenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tsk_orddiffwork { get; set; }

    /// <summary>
    /// lavoro  rimasta da ordinare
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tsk_ordremwork { get; set; }

    /// <summary>
    /// totale qta programmato((in relazione al campo totcost))
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tsk_totqta { get; set; }

    /// <summary>
    /// totale differenzaqta (in relazione al campo precedente)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tsk_totdiffqta { get; set; }

    /// <summary>
    /// totale lavoro programmato((in relazione al campo totcost))
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tsk_totwork { get; set; }

    /// <summary>
    /// totale differenza lavoro (in relazione al campo precedente)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tsk_totdiffwork { get; set; }

    /// <summary>
    /// quantità offerte effettivamente
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tsk_offqta { get; set; }

    /// <summary>
    /// quantità programmata su offerte
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tsk_offqtaprg { get; set; }

    /// <summary>
    /// quantità offerte differenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tsk_offdiffqta { get; set; }

    /// <summary>
    /// quantità rimasta da offerte
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tsk_offremqta { get; set; }

    /// <summary>
    /// lavoro  di offerte effettivamente
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tsk_offwork { get; set; }

    /// <summary>
    /// lavoro  programmata su offerte
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tsk_offworkprg { get; set; }

    /// <summary>
    /// lavoro  offerte differenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tsk_offdiffwork { get; set; }

    /// <summary>
    /// lavoro  rimasta da offerte
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tsk_offremwork { get; set; }

    /// <summary>
    /// ricalcola durata/data fine attività (S=data fine/N=no/L=duratab e data fine)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tsk_ricdur { get; set; } = null!;

    /// <summary>
    /// Durata programmata(=current)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tsk_dur { get; set; }

    /// <summary>
    /// Durata effettiva
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tsk_actdur { get; set; }

    /// <summary>
    /// Durata rimanente
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tsk_remdur { get; set; }

    /// <summary>
    /// Durata prevista (base)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tsk_basedur { get; set; }

    /// <summary>
    /// Durata differenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tsk_diffdur { get; set; }

    /// <summary>
    /// n. figli (solo se summary=S)
    /// </summary>
    public int tsk_nfigli { get; set; }

    /// <summary>
    /// % di completamento dell&apos;emiss. ordini sul task
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tsk_pctordcomp { get; set; }

    /// <summary>
    /// totale costo effettivo programmato(in relaz. al max(ordinato, effettivo))
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tsk_totactcost { get; set; }

    /// <summary>
    /// totale  costo rimanente (in relazione al campo prcedente)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tsk_totremcost { get; set; }

    /// <summary>
    /// tipo vincolo (non gestito)
    /// </summary>
    public short tsk_tipovinc { get; set; }

    /// <summary>
    /// data vincolo (non gestito)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tsk_dtvinc { get; set; }

    /// <summary>
    /// priorità (non usato)
    /// </summary>
    public short tsk_prior { get; set; }

    /// <summary>
    /// unità di lavoro (non usato)
    /// </summary>
    public short tsk_unlav { get; set; }

    /// <summary>
    /// commessa successore
    /// </summary>
    public int tsk_commesu { get; set; }

    /// <summary>
    /// tempo di ritardo nel link (formato HH,CCCCC )
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tsk_ritardo { get; set; }

    /// <summary>
    /// id. dello schema di commessa da cui il task è ereditato
    /// </summary>
    public int tsk_schemaid { get; set; }

    /// <summary>
    /// cod. mag per approv. interni
    /// </summary>
    public short tsk_codmaga { get; set; }

    /// <summary>
    /// cod. fase articolo  per approv. interni
    /// </summary>
    public short tsk_fase { get; set; }
}
