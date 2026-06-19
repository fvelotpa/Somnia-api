using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Collegamenti tra anagr. CFS ditta  e riclasif.
/// </summary>
public partial class aleset
{
    /// <summary>
    /// id alerting (globale database)
    /// </summary>
    [Key]
    public int als_id { get; set; }

    /// <summary>
    /// descrizione alert
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string als_descale { get; set; } = null!;

    /// <summary>
    /// per ditta S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string als_perditta { get; set; } = null!;

    /// <summary>
    /// codice ditta (se per ditta)
    /// </summary>
    [StringLength(12)]
    [Unicode(false)]
    public string als_codditt { get; set; } = null!;

    /// <summary>
    /// tipo lancio : T=da programma timer, P=da programma interattivo (es. BSORGSOR)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string als_fllancio { get; set; } = null!;

    /// <summary>
    /// mittente (operat) (CURRENT = operatore corrente)
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string als_mitt { get; set; } = null!;

    /// <summary>
    /// destinatari (operat), separati da ;
    /// </summary>
    [Unicode(false)]
    public string? als_dest { get; set; }

    /// <summary>
    /// destinatari (nome macchina), separati da ; (NON USATO)
    /// </summary>
    [Unicode(false)]
    public string? als_destmach { get; set; }

    /// <summary>
    /// descrizioen messaggio alert (con % come segnaposto per i parametri) (NON USATO)
    /// </summary>
    [Unicode(false)]
    public string? als_descr { get; set; }

    /// <summary>
    /// Tipo ALert Popup (P=pop-up M=e-mail C=attività crm A=att.cust-serv E=esecuzione funzione/script Z=altro)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string als_tipop { get; set; } = null!;

    /// <summary>
    /// Tipo ALert Mail (P=pop-up M=e-mail C=attività crm A=att.cust-serv E=esecuzione funzione/script Z=altro)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string als_tipom { get; set; } = null!;

    /// <summary>
    /// Tipo ALert attività crm (P=pop-up M=e-mail C=attività crm A=att.cust-serv E=esecuzione funzione/script Z=altro)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string als_tipoc { get; set; } = null!;

    /// <summary>
    /// Tipo ALert attività customer service (P=pop-up M=e-mail C=attività crm A=att.cust-serv E=esecuzione funzione/script Z=altro)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string als_tipoa { get; set; } = null!;

    /// <summary>
    /// Tipo ALert esec. funzione (P=pop-up M=e-mail C=attività crm A=att.cust-serv E=esecuzione funzione/script Z=altro)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string als_tipoe { get; set; } = null!;

    /// <summary>
    /// Tipo ALert altro (P=pop-up M=e-mail C=attività crm A=att.cust-serv E=esecuzione funzione/script Z=altro)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string als_tipoz { get; set; } = null!;

    /// <summary>
    /// Priorità (1=normale, 0.5 bassa, 2 = alta)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal als_prior { get; set; }

    /// <summary>
    /// Nome programma (es. BSORGSOR)
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string als_nomprog { get; set; } = null!;

    /// <summary>
    /// ID evento all&apos;interno del programma (es. 1=test insoluti, 2=test fido, ecc.)
    /// </summary>
    public int als_idevprg { get; set; }

    /// <summary>
    /// data ora partenza schedulazione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? als_dataorap { get; set; }

    /// <summary>
    /// periodicità in ore (e decimali di ora) schedulazione
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal als_period { get; set; }

    /// <summary>
    /// data ora ultima esecuzione schedulazione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? als_dataoraue { get; set; }

    /// <summary>
    /// cod. procedura (proced , per ora) per valutare la condizione
    /// </summary>
    public int als_codprocc { get; set; }

    /// <summary>
    /// cod. procedura (proced , per ora) da eseguire
    /// </summary>
    public int als_codproce { get; set; }

    /// <summary>
    /// cod. tipo attività per scrittura di cract/attprevc
    /// </summary>
    public short als_codtaco { get; set; }

    /// <summary>
    /// oggetto per cract/attprevc
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? als_oggetto { get; set; }

    /// <summary>
    /// in ore le ore da aggiungere alla data esecuzione per l&apos;attività da generare in cract/attprevc
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal als_addore { get; set; }

    /// <summary>
    /// data ora ultima esecuzione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? als_dataorau { get; set; }

    /// <summary>
    /// alert attivo S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string als_attivo { get; set; } = null!;

    /// <summary>
    /// Tipo Alert Workflow  (w = workflow P=pop-up M=e-mail C=attività crm A=att.cust-serv E=esecuzione funzione/script Z=altro)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string als_tipow { get; set; } = null!;

    /// <summary>
    /// Tipo Alert Mail Specifiche (S = invio mail a e-mail specificate in &apos;als_mails&apos;, P=pop-up M=e-mail C=attività crm A=att.cust-serv E=esecuzione funzione/script Z=altro)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string als_tipos { get; set; } = null!;

    /// <summary>
    /// indirizzi e-mail (separati da ;) usato quando als_tipos = &apos;S&apos;
    /// </summary>
    [Unicode(false)]
    public string? als_mails { get; set; }

    /// <summary>
    /// workflow: modello di processo da istanziare quando als_tipow = &apos;S&apos; (wfmproces)
    /// </summary>
    public int als_idmproces { get; set; }
}
