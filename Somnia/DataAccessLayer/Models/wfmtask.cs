using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Modelli di Task di un determinato modello di Processo
/// </summary>
[Table("wfmtask")]
public partial class wfmtask
{
    /// <summary>
    /// Codice univoco del modello di task
    /// </summary>
    [Key]
    public int mta_idtask { get; set; }

    /// <summary>
    /// Codice del modello di processo di appartenenza
    /// </summary>
    public int mta_idmproces { get; set; }

    /// <summary>
    /// Numero del task all&apos;interno del processo
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string mta_numtask { get; set; } = null!;

    /// <summary>
    /// Nome del Task
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string mta_nome { get; set; } = null!;

    /// <summary>
    /// Descrizione
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? mta_descr { get; set; }

    /// <summary>
    /// Tipologia di task (Apertura &apos;A&apos;, Chiusura &apos;C&apos;, Standard &apos;S&apos;, Custom &apos;X&apos;, Decisionale &apos;D&apos;, Apertura/Decisionale &apos;AD&apos;, Attesa &apos;W&apos;)
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string mta_tipo { get; set; } = null!;

    /// <summary>
    /// Codice del gruppo di lavoro associato al task
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? mta_codgruppo { get; set; }

    /// <summary>
    /// Codice dell&apos;operatore associato al task
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? mta_opnome { get; set; }

    /// <summary>
    /// Coordinata X (LEFT) del nodo
    /// </summary>
    public int mta_coordx { get; set; }

    /// <summary>
    /// Coordinata Y (TOP) del nodo
    /// </summary>
    public int mta_coordy { get; set; }

    /// <summary>
    /// Percentuale della dimensione del nodo
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mta_sizeperc { get; set; }

    /// <summary>
    /// Flag che obbliga l&apos;inserimento di note in chiusura dell&apos;istanza di task
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mta_noteob { get; set; } = null!;

    /// <summary>
    /// Obbliga l&apos;inserimento della password alla chiusura del task
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mta_password { get; set; } = null!;

    /// <summary>
    /// Flag che permette di annullare l&apos;istanza di task
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mta_annul { get; set; } = null!;

    /// <summary>
    /// Note
    /// </summary>
    [Unicode(false)]
    public string? mta_note { get; set; }

    /// <summary>
    /// Tipologia di durata prevista (&apos;G&apos; = Giorni, &apos;H&apos; = Ore)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mta_duratatipo { get; set; } = null!;

    /// <summary>
    /// Stima della durata di esecuzione del task espresso in ore
    /// </summary>
    public int mta_durata { get; set; }

    /// <summary>
    /// Codice della regola di controllo attivazione task
    /// </summary>
    public int mta_regctrin { get; set; }

    /// <summary>
    /// Codice della  regola di controllo chiusura task
    /// </summary>
    public int mta_regctrout { get; set; }

    /// <summary>
    /// Codice della regola di aggiornamento apertura task
    /// </summary>
    public int mta_regupdin { get; set; }

    /// <summary>
    /// Codice della regola di aggiornamento chiusura task
    /// </summary>
    public int mta_regupdout { get; set; }

    /// <summary>
    /// Nome Programma assegnato al task (NomeDLL.NomeCLASSE)
    /// </summary>
    [StringLength(200)]
    [Unicode(false)]
    public string? mta_nomprog { get; set; }

    /// <summary>
    /// Flag per la notifica via mail all&apos;avvio del task
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mta_nimail { get; set; } = null!;

    /// <summary>
    /// Flag per la notifica via popup all&apos;avvio del task
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mta_nipopup { get; set; } = null!;

    /// <summary>
    /// Flag per la notifica via B4p all&apos;avvio del task
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mta_nib4p { get; set; } = null!;

    /// <summary>
    /// Codice modello mail di notifica all&apos;avvio del task
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? mta_nicodtestom { get; set; }

    /// <summary>
    /// Abilita Gruppo come destinatario della notifica all&apos;avvio del task
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mta_nidestg { get; set; } = null!;

    /// <summary>
    /// Abilita Utente Assegnato in apertura come destinatario della notifica all&apos;avvio del task
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mta_nidestu { get; set; } = null!;

    /// <summary>
    /// Abilita Operatore come destinatario della notifica all&apos;avvio del task
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mta_nidesto { get; set; } = null!;

    /// <summary>
    /// Operatore destinatario della notifica all&apos;avvio del task
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? mta_nioperat { get; set; }

    /// <summary>
    /// Flag per la notifica via mail alla chiusura del task
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mta_nomail { get; set; } = null!;

    /// <summary>
    /// Flag per la notifica via popup alla chiusura del task
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mta_nopopup { get; set; } = null!;

    /// <summary>
    /// Flag per la notifica via B4p alla chiusura del task
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mta_nob4p { get; set; } = null!;

    /// <summary>
    /// Codice modello mail di notifica allchiusura del task
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? mta_nocodtestom { get; set; }

    /// <summary>
    /// Abilita Gruppo come destinatario della notifica alla chiusura del task
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mta_nodestg { get; set; } = null!;

    /// <summary>
    /// Abilita Operatore come destinatario della notifica alla chiusura del task
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mta_nodesto { get; set; } = null!;

    /// <summary>
    /// Abilita Agente come destinatario della notifica alla chiusura del task
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mta_nodesta { get; set; } = null!;

    /// <summary>
    /// Abilita Cliente/Fornitore come destinatario della notifica alla chiusura del task
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mta_nodestc { get; set; } = null!;

    [StringLength(4)]
    [Unicode(false)]
    public string? mta_nocodruaz { get; set; }

    /// <summary>
    /// Operatore destinatario della notifica alla chiusura del task
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? mta_nooperat { get; set; }

    public short mta_nocage { get; set; }

    /// <summary>
    /// Auto assegnazione utente dal task padre
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mta_opassauto { get; set; } = null!;

    /// <summary>
    /// Obbliga assegnazione manuale utente in apertura
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mta_opassmanu { get; set; } = null!;

    /// <summary>
    /// Auto-Completamento alla scadenza (BATCH)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mta_opautocomp { get; set; } = null!;

    /// <summary>
    /// Invita l&apos;utente ad inserire una durata o una data scadenza in apertura del task
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mta_opdurata { get; set; } = null!;

    /// <summary>
    /// Auto assegnazione task al responsabile
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mta_opresponsabile { get; set; } = null!;
}
