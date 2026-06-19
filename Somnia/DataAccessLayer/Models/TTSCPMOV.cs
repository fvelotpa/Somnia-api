using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "scm_tipork", "scm_progr", "scm_riga", "codditt")]
[Table("TTSCPMOV")]
[Index("scm_codcapi", Name = "TTSCPMOV_keyqua")]
public partial class TTSCPMOV
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    /// <summary>
    /// Tipo record:  S=schema di prev
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string scm_tipork { get; set; } = null!;

    /// <summary>
    /// Id dello sch. di prevent.
    /// </summary>
    [Key]
    public int scm_progr { get; set; }

    /// <summary>
    /// Num. progressivo riga nello schema (=id del task nello schema)
    /// </summary>
    [Key]
    public int scm_riga { get; set; }

    /// <summary>
    /// Cod. Capitolo
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string scm_codcapi { get; set; } = null!;

    /// <summary>
    /// descr. capitolo
    /// </summary>
    [StringLength(80)]
    [Unicode(false)]
    public string? scm_descapi { get; set; }

    /// <summary>
    /// Cod. target
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string scm_codtarg { get; set; } = null!;

    /// <summary>
    /// Descr target
    /// </summary>
    [StringLength(80)]
    [Unicode(false)]
    public string? scm_destarg { get; set; }

    /// <summary>
    /// cod. task padre per liv 2
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string scm_codctap { get; set; } = null!;

    /// <summary>
    /// descrizione del task padre (per livello2)
    /// </summary>
    [StringLength(80)]
    [Unicode(false)]
    public string? scm_desctap { get; set; }

    /// <summary>
    /// cod. task (per ident. voci di commessa e listini cliente voci commessa)
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string scm_codctas { get; set; } = null!;

    /// <summary>
    /// descrizione del task/voce di commessa
    /// </summary>
    [StringLength(80)]
    [Unicode(false)]
    public string? scm_descr { get; set; }

    /// <summary>
    /// Posizione (per ordinamento righe in WBS)
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string scm_posiz { get; set; } = null!;

    /// <summary>
    /// livello (0=capitolo 1 =target, 2=attività, 3 =sottoattività)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string scm_livello { get; set; } = null!;

    /// <summary>
    /// E&apos; una attività di riepilogo S/N (N=ultimo livello)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string scm_summary { get; set; } = null!;

    /// <summary>
    /// id. della riga padre(cioè di livello superiore)
    /// </summary>
    public int scm_uidpadre { get; set; }

    /// <summary>
    /// flag se preventivi a livello di gruppo (S/N) (solo per i  rk di liv 0 1 e 2)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string scm_prevgrup { get; set; } = null!;

    /// <summary>
    /// flag S/N livello programmazione date (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string scm_progdate { get; set; } = null!;

    /// <summary>
    /// data ora creazione/modifica record
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime scm_ultagg { get; set; }

    /// <summary>
    /// Nome utente creatore/modificatore del record
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? scm_opnome { get; set; }

    /// <summary>
    /// costo unit previsto (baseline)
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal scm_basecostun { get; set; }

    /// <summary>
    /// prezzo unit previsto (baseline) (nel preventivo esterno)
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal scm_baseprzun { get; set; }

    /// <summary>
    /// prezzo previsto (baseline) (nel preventivo esterno)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal scm_baseprz { get; set; }

    /// <summary>
    /// Lavoro (in minuti o qta)previsto (=baseline)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal scm_basework { get; set; }

    /// <summary>
    /// quantità pevista
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal scm_baseqta { get; set; }

    /// <summary>
    /// costo previsto (baseline)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal scm_basecost { get; set; }

    /// <summary>
    /// cod. fornitore (ove applicabile)
    /// </summary>
    public int scm_codforn { get; set; }

    /// <summary>
    /// cod. interlocutore incaricato ( tipo: risorsa)(può essere fornitore, operaio, persona dell&apos;ord. ecc)-&gt; progr. di organig
    /// </summary>
    public int scm_codinca { get; set; }

    /// <summary>
    /// cod. interlocutore destinatario (sempre di organig)
    /// </summary>
    public int scm_coddestin { get; set; }

    /// <summary>
    /// id del task successore
    /// </summary>
    public int scm_success { get; set; }

    /// <summary>
    /// Relaz. col  task successore
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string scm_relsucc { get; set; } = null!;

    /// <summary>
    /// Cod. tipo task ( inner join TABTTAS)
    /// </summary>
    public short scm_codttas { get; set; }

    /// <summary>
    /// Cod. articolo
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? scm_codart { get; set; }

    /// <summary>
    /// Cod. lavorazione
    /// </summary>
    public short scm_codlavo { get; set; }

    /// <summary>
    /// Conto di CA
    /// </summary>
    public int scm_contoca { get; set; }

    /// <summary>
    /// Centro di lavoro (?)
    /// </summary>
    public short scm_codcent { get; set; }

    /// <summary>
    /// Centro di CA
    /// </summary>
    public short scm_codcena { get; set; }

    /// <summary>
    /// dare/avere di CA
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string scm_darave { get; set; } = null!;

    /// <summary>
    /// Cod. linea CA
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string scm_codcfam { get; set; } = null!;

    /// <summary>
    /// Es. comp. CA
    /// </summary>
    public short scm_escompca { get; set; }

    /// <summary>
    /// Un. misura qta
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string scm_ump { get; set; } = null!;

    /// <summary>
    /// Un. misura lavoro (?)
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string scm_umwork { get; set; } = null!;

    /// <summary>
    /// note (memo)
    /// </summary>
    [Unicode(false)]
    public string? scm_note1 { get; set; }

    /// <summary>
    /// note (stringa 255 car)
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? scm_note2 { get; set; }

    /// <summary>
    /// Tipo attività : 1=app. est.=forn.,  2=lav interna 3 = lav. Terzista 4=prelievo 5=appr. interno 6=sped cant 7=sped terz. 8=prel per lav interna 9=timesheet A=da CG 0=altro B=appr.mrp prod/cant C=appr.MRP sped.terz.
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string scm_tipotask { get; set; } = null!;

    /// <summary>
    /// tipo gest costi : 1=solo pianif 2=solo costo 3=costo e qta 4=costo e lavoro 5=costo,qta e lavoro
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string scm_gestcost { get; set; } = null!;

    /// <summary>
    /// Si considera materiale già consegnato sul cantiere? S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string scm_sulcant { get; set; } = null!;

    /// <summary>
    /// genera richiesta di acquisto ? S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string scm_genrda { get; set; } = null!;

    /// <summary>
    /// Riga di solo ricarico preventivazione ? N=no S=solo costo preventivo E=prev e consuntivo T=total. progr, P=Tot. parziale
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string scm_ricprev { get; set; } = null!;

    /// <summary>
    /// Perc di ricarico sul totale parziale (preventivazione)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal scm_percpz { get; set; }

    /// <summary>
    /// Perc di ricarico sul totale progressivo  (preventivazione)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal scm_percpr { get; set; }

    /// <summary>
    /// nome del doc. modello (dot) da utilizzare
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? scm_nomemod { get; set; }

    /// <summary>
    /// nome del doc da generare
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? scm_nomedoc { get; set; }

    /// <summary>
    /// cod. ruolo az. dell&apos;uente che può modificare questo record
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string scm_codrumod { get; set; } = null!;

    [StringLength(50)]
    [Unicode(false)]
    public string? scm_desforn { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? scm_desinca { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? scm_desdestin { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? scm_desttas { get; set; }

    [StringLength(255)]
    [Unicode(false)]
    public string? scm_desart { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? scm_deslavo { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? scm_descontoca { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? scm_descent { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? scm_descena { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? scm_descfam { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? scm_desdata1 { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? scm_desdata2 { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? scm_desdata3 { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? scm_desdata4 { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? scm_desdata5 { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? scm_desrumod { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? scm_desdeadl { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? scm_desstart { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? scm_desfinish { get; set; }

    /// <summary>
    /// cod. Voce di listino preventivaz.
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string? scm_codvcl { get; set; }

    /// <summary>
    /// Moltipl. prezzo/qta
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal scm_perqta { get; set; }

    /// <summary>
    /// posizione del capitolo (questo ed i successivi solo per le stampe..)
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string scm_posiz0 { get; set; } = null!;

    /// <summary>
    /// uid del capitolo
    /// </summary>
    public int scm_uid0 { get; set; }

    /// <summary>
    /// posizione del target
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string scm_posiz1 { get; set; } = null!;

    /// <summary>
    /// uid del target
    /// </summary>
    public int scm_uid1 { get; set; }

    /// <summary>
    /// posizione del task padre
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string scm_posiz2 { get; set; } = null!;

    /// <summary>
    /// uid del task padre
    /// </summary>
    public int scm_uid2 { get; set; }

    /// <summary>
    /// posizione del task (liv 3)
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string scm_posiz3 { get; set; } = null!;

    /// <summary>
    /// uid del task
    /// </summary>
    public int scm_uid3 { get; set; }

    /// <summary>
    /// Numero layout predefinito
    /// </summary>
    public short scm_nlayout { get; set; }

    /// <summary>
    /// Durata prevista
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal scm_basedur { get; set; }

    /// <summary>
    /// ric. automatico durata S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string scm_ricdur { get; set; } = null!;

    /// <summary>
    /// n. figli (solo se summary=S)
    /// </summary>
    public int scm_nfigli { get; set; }

    /// <summary>
    /// tempo di ritardo nel link (formato HH,CCCCC )
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal scm_ritardo { get; set; }

    /// <summary>
    /// cod. mag per approv. interni
    /// </summary>
    public short scm_codmaga { get; set; }

    /// <summary>
    /// cod. fase articolo  per approv. interni
    /// </summary>
    public short scm_fase { get; set; }
}
