using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Log delle attività
/// </summary>
[PrimaryKey("al_progr", "codditt")]
[Table("actlog")]
[Index("al_nomtab", Name = "actlog_al_nometab")]
[Index("al_nomogglog", Name = "actlog_al_nomogglog")]
[Index("al_opnome", Name = "actlog_al_opnome")]
public partial class actlog
{
    /// <summary>
    /// cod. ditta
    /// </summary>
    [Key]
    [StringLength(20)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// numero progressivo automatico
    /// </summary>
    [Key]
    public int al_progr { get; set; }

    /// <summary>
    /// nome oggetto di log /
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string al_nomogglog { get; set; } = null!;

    /// <summary>
    /// nome tabella
    /// </summary>
    [StringLength(100)]
    [Unicode(false)]
    public string al_nomtab { get; set; } = null!;

    /// <summary>
    /// tipo oggetto log (D=documento, E=elaborazione)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string al_tipoogglog { get; set; } = null!;

    /// <summary>
    /// tabella primaria S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string al_tabprim { get; set; } = null!;

    /// <summary>
    /// descr. oggetto log (tipo di elaborazione con parametri) (solo per E) (anche per D  : es. Modifica DDT emesso n. 556 del ...)
    /// </summary>
    [Unicode(false)]
    public string? al_desogglog { get; set; }

    /// <summary>
    /// data e ora elaborazione/operazione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime al_data { get; set; }

    /// <summary>
    /// nome utente che ha fatto l&apos;operazione
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string al_opnome { get; set; } = null!;

    /// <summary>
    /// nome programma
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string al_nomprog { get; set; } = null!;

    /// <summary>
    /// tipo mod. documento/record (A=annulla M=modifica) (solo per D) (I=inserisci, non usato)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string al_tipoop { get; set; } = null!;

    /// <summary>
    /// stringone chiave del record (solo per D) in fomato where
    /// </summary>
    [Unicode(false)]
    public string? al_key { get; set; }

    /// <summary>
    /// stringone area dati del record (solo per D)  valori separati da un carattere speciale, in ordine di campo
    /// </summary>
    [Unicode(false)]
    public string? al_dati { get; set; }

    /// <summary>
    /// numero progressivo correlato della tabella principale (solo per D)
    /// </summary>
    public int al_progrpadr { get; set; }

    /// <summary>
    /// Conto
    /// </summary>
    public int al_conto { get; set; }

    /// <summary>
    /// Codice lead
    /// </summary>
    public int al_codlead { get; set; }

    /// <summary>
    /// Organizzazione
    /// </summary>
    public int al_organig { get; set; }

    /// <summary>
    /// Codice anagrafica generale
    /// </summary>
    public int al_codanag { get; set; }

    /// <summary>
    /// Codice agente
    /// </summary>
    public short al_codcage { get; set; }

    /// <summary>
    /// Nome database
    /// </summary>
    [StringLength(25)]
    [Unicode(false)]
    public string? al_azienda { get; set; }

    /// <summary>
    /// Codice obiettivo
    /// </summary>
    public int al_codobi { get; set; }
}
