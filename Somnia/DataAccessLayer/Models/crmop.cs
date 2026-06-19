using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Accessi operatori per CRM
/// </summary>
[PrimaryKey("cop_opnome", "codditt")]
[Table("crmop")]
public partial class crmop
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// nome operatore
    /// </summary>
    [Key]
    [StringLength(20)]
    [Unicode(false)]
    public string cop_opnome { get; set; } = null!;

    /// <summary>
    /// Tipo di accesso in vis. dati : T=tutti i dati P=solo i propri C=custom/personlizato (=con regola)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string cop_accvis { get; set; } = null!;

    /// <summary>
    /// Regola per il diritto di visualizzazione (elenco valori sep da ; con i cod. organig degli incaricati)
    /// </summary>
    [Unicode(false)]
    public string? cop_regvis { get; set; }

    /// <summary>
    /// Tipo di accesso in mod./can dati : T=tutti i dati P=solo i propri C=custom/personlizato (=con regola)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string cop_accmod { get; set; } = null!;

    /// <summary>
    /// Regola per il diritto dimodifica/cancellazione
    /// </summary>
    [Unicode(false)]
    public string? cop_regmod { get; set; }

    /// <summary>
    /// Amministratore per i fornitori :  S/N (S=vede e modifica anche i fornitori N=no )
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string cop_amm { get; set; } = null!;
}
