using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Opportunità (CRM)
/// </summary>
[PrimaryKey("op_codoppo", "codditt")]
[Table("opportun")]
public partial class opportun
{
    /// <summary>
    /// cod ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// cod (id) opportunità
    /// </summary>
    [Key]
    public int op_codoppo { get; set; }

    /// <summary>
    /// Codice lead
    /// </summary>
    public int op_codlead { get; set; }

    /// <summary>
    /// descr. opportunità (sintetica)
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string op_oggetto { get; set; } = null!;

    /// <summary>
    /// cod. articolo oggetto
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? op_codart { get; set; }

    /// <summary>
    /// Stato : A=aperto, da trattare S=sospeso da riprendere O=sospeso in attesa risposta su offerta C=chiuso con succ Z=chiuso abband. D=da verificare
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string op_status { get; set; } = null!;

    public int op_opinc { get; set; }

    /// <summary>
    /// Note
    /// </summary>
    [Unicode(false)]
    public string? op_note { get; set; }

    /// <summary>
    /// cod. modalità acq. opportunità
    /// </summary>
    public short op_codperv { get; set; }

    /// <summary>
    /// Cod. tipo opportunità
    /// </summary>
    public short op_codtopp { get; set; }

    /// <summary>
    /// cod. causale chiusura/sospensione (-&gt;tabmsos)
    /// </summary>
    public short op_codmsos { get; set; }

    /// <summary>
    /// Data ultimo aggiorn.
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
    /// Cod. segnalatore (-&gt;anagra)
    /// </summary>
    public int op_conseg { get; set; }

    /// <summary>
    /// Cod. 1.o agente
    /// </summary>
    public short op_agente { get; set; }

    /// <summary>
    /// Cod. 2.o agente
    /// </summary>
    public short op_agente2 { get; set; }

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
    /// cod. concorrente principale (-&gt;tabcptr)
    /// </summary>
    public short op_codcptr { get; set; }

    /// <summary>
    /// cod. conto del partner -&gt;anagra
    /// </summary>
    public int op_codpartn { get; set; }

    /// <summary>
    /// Data
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime op_datopp { get; set; }

    /// <summary>
    /// Server : Data/ora ultimo agg. (GMT)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? op_servdtua { get; set; }

    /// <summary>
    /// Server : cancellato s/n
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string op_servdeleted { get; set; } = null!;

    /// <summary>
    /// client remoto : cod. opport provvisorio (per gli inseriti non ancora aggiornati sul server.)
    /// </summary>
    public int op_clircodoprov { get; set; }

    /// <summary>
    /// client remoto : cancellato s/n
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string op_clirdeleted { get; set; } = null!;

    /// <summary>
    /// client remoto : aggiornato s/n (se ciè stato inserito, modificato, cancellato dall&apos;ultima sincronia)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string op_clirupdated { get; set; } = null!;

    /// <summary>
    /// client remoto : Data/ora ultimo agg. (GMT)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? op_clirdtua { get; set; }

    /// <summary>
    /// Data chiusura trattativa
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? op_datchiu { get; set; }

    /// <summary>
    /// Cod. campagna
    /// </summary>
    public short op_codcamp { get; set; }

    /// <summary>
    /// Nome operatore &apos; new crm : rel 15
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string op_opnomeinc { get; set; } = null!;

    /// <summary>
    /// Cod. 3.o agente
    /// </summary>
    public short op_agente3 { get; set; }

    /// <summary>
    /// Cod. 4.o agente
    /// </summary>
    public short op_agente4 { get; set; }

    /// <summary>
    /// Cod. 5.o agente
    /// </summary>
    public short op_agente5 { get; set; }

    /// <summary>
    /// Codice destinazione diversa lead (diverso da 0 se attivata l&apos;opzione per gestire le destinazioni diverse sui leads)
    /// </summary>
    public int op_codleaddest { get; set; }

    /// <summary>
    /// Ricavo previsto
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal op_ricprev { get; set; }

    /// <summary>
    /// Percentuale di chiusura positiva
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal op_percpos { get; set; }

    /// <summary>
    /// Consente la chiusura automatica dell&apos;offerta (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string op_chiudi { get; set; } = null!;
}
