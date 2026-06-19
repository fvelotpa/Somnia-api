using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Chiamate assistenza (CAS)
/// </summary>
[PrimaryKey("op_codchia", "codditt")]
[Table("nnchiam")]
public partial class nnchiam
{
    /// <summary>
    /// cod ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// cod (id) chiamata (***)
    /// </summary>
    [Key]
    public int op_codchia { get; set; }

    /// <summary>
    /// Codice lead
    /// </summary>
    public int op_codlead { get; set; }

    /// <summary>
    /// cod. cliente (se non hai crm)
    /// </summary>
    public int op_conto { get; set; }

    /// <summary>
    /// cod. destinaz (se non hai crm)
    /// </summary>
    public int op_coddest { get; set; }

    /// <summary>
    /// descr. chiamata (sintetica)
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string op_oggetto { get; set; } = null!;

    /// <summary>
    /// cod. articolo oggetto della chiamata (modello del prodotto che ha il problema a cui il prb si riferisce)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? op_codart { get; set; }

    /// <summary>
    /// Stato : A=aperto, da trattare S=sospeso da riprendere O=sospeso in attesa risposta su offerta C=chiuso con succ Z=chiuso non riparato D=da verificare R=attesa ric. Q=ordina. ricambi H=att.ric.appar. I=attesa sped.app E=esecuz.B=altro
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string op_status { get; set; } = null!;

    /// <summary>
    /// operatore incaricato (organig, della ditta)
    /// </summary>
    public int op_opinc { get; set; }

    /// <summary>
    /// Note
    /// </summary>
    [Unicode(false)]
    public string? op_note { get; set; }

    /// <summary>
    /// cod. modalità acq. chiamata
    /// </summary>
    public short op_codperv { get; set; }

    /// <summary>
    /// Cod. tipo chiamata (-&gt;tabtchi)
    /// </summary>
    public short op_codtchi { get; set; }

    /// <summary>
    /// cod. causale chiusura/sospensione (-&gt;tabmsos)
    /// </summary>
    public short op_codmsos { get; set; }

    /// <summary>
    /// Data ultimo aggiorn. (e ora)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? op_ultagg { get; set; }

    /// <summary>
    /// Nome op. ultima modifica
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? op_opnome { get; set; }

    /// <summary>
    /// Data apertura chiamata (***)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime op_datchia { get; set; }

    /// <summary>
    /// Data chiusura chiamata
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? op_datchiu { get; set; }

    /// <summary>
    /// aperta commessa S/N (da qui : ***)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string op_apcomm { get; set; } = null!;

    /// <summary>
    /// n. commessa
    /// </summary>
    public int op_commeca { get; set; }

    /// <summary>
    /// cod. linea/fam (CA)
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string op_codcfam { get; set; } = null!;

    /// <summary>
    /// cod. centro di costo CA
    /// </summary>
    public short op_codcena { get; set; }

    /// <summary>
    /// n. pezzi che hanno il problema (=numero matricole da inserire)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal op_quant { get; set; }

    /// <summary>
    /// numero contratto di assistenza
    /// </summary>
    public int op_numcontr { get; set; }

    /// <summary>
    /// numero id. prepagato (futuro)
    /// </summary>
    public int op_idprepag { get; set; }

    /// <summary>
    /// campo libero stringa
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? op_libstr1 { get; set; }

    /// <summary>
    /// campo libero intero
    /// </summary>
    public short op_libint1 { get; set; }

    /// <summary>
    /// operatore responsabile (organig, della ditta)
    /// </summary>
    public int op_opresp { get; set; }

    /// <summary>
    /// priorità (1=normale, 0.5 bassa, 2 = alta ecc.)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal op_prior { get; set; }

    /// <summary>
    /// cod. fatturazione cliente
    /// </summary>
    public int op_contofat { get; set; }

    /// <summary>
    /// cod. fatturazione fornitore (per interv. parte in garanzia)
    /// </summary>
    public int op_contofatf { get; set; }

    /// <summary>
    /// operatore responsabile del cliente (organig, del lead)
    /// </summary>
    public int op_respcl { get; set; }

    /// <summary>
    /// Assegnato s/n
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string op_assegnato { get; set; } = null!;

    /// <summary>
    /// cod. problema (-&gt;tabprob)
    /// </summary>
    public int op_codprob { get; set; }

    /// <summary>
    /// persona del lead (descrittivo)
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? op_persona { get; set; }

    /// <summary>
    /// Reso merce autorizzato S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string op_rma { get; set; } = null!;

    /// <summary>
    /// Arrivato materiale in c/lav S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string op_arrmat { get; set; } = null!;

    /// <summary>
    /// Restituito mat in c/lav S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string op_restmat { get; set; } = null!;

    /// <summary>
    /// Data scadenza chiamata
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? op_datscad { get; set; }

    /// <summary>
    /// ora ric. chiamata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal op_orachia { get; set; }

    /// <summary>
    /// ora scad. chiamata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal op_orascad { get; set; }

    /// <summary>
    /// ora chiusura chiamata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal op_orachiu { get; set; }

    /// <summary>
    /// operatore che ha  ricevuto chiamata (organig, della ditta)
    /// </summary>
    public int op_opricc { get; set; }

    /// <summary>
    /// prima matricola/rilascio
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? op_matric1 { get; set; }

    /// <summary>
    /// numero contratto passivo (col fornitore)
    /// </summary>
    public int op_numcontrp { get; set; }

    /// <summary>
    /// Codice CUP
    /// </summary>
    [StringLength(15)]
    [Unicode(false)]
    public string? op_cup { get; set; }

    /// <summary>
    /// Codice CIG
    /// </summary>
    [StringLength(15)]
    [Unicode(false)]
    public string? op_cig { get; set; }

    /// <summary>
    /// Riferimento ordine Pubblica amministrazione
    /// </summary>
    [StringLength(100)]
    [Unicode(false)]
    public string? op_riferimpa { get; set; }

    /// <summary>
    /// cod. divisione CA2
    /// </summary>
    public short op_coddivi { get; set; }

    /// <summary>
    /// cod cliente CA2
    /// </summary>
    public int op_codcli { get; set; }

    /// <summary>
    /// cod. stabilimento CA2
    /// </summary>
    public int op_codstab { get; set; }

    /// <summary>
    /// Listino applicato
    /// </summary>
    public short op_listino { get; set; }

    /// <summary>
    /// ID riga univoco per progetto
    /// </summary>
    public int op_ivmid { get; set; }

    /// <summary>
    /// Codice destinazione diversa lead (diverso da 0 se attivata l&apos;opzione per gestire le destinazioni diverse sui leads)
    /// </summary>
    public int op_codleaddest { get; set; }

    /// <summary>
    /// Sottocommessa
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string op_subcommeca { get; set; } = null!;

    /// <summary>
    /// Tel./Cell. Segnalatore
    /// </summary>
    [StringLength(18)]
    public string? op_telefsegn { get; set; }

    /// <summary>
    /// Email Segnalatore
    /// </summary>
    [StringLength(100)]
    public string? op_emailsegn { get; set; }

    /// <summary>
    /// Origine Chiamata (vuoto=non definito, T=telefono, E=email, W=sito web)
    /// </summary>
    [StringLength(1)]
    public string op_origchiam { get; set; } = null!;

    /// <summary>
    /// Codice guasto (-&gt;tabtgua)
    /// </summary>
    public short op_codtgua { get; set; }

    /// <summary>
    /// Codice priorità del cliente
    /// </summary>
    [StringLength(9)]
    public string op_codprio { get; set; } = null!;
}
