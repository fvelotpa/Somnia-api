using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Configurazione magazzino automatico
/// </summary>
[PrimaryKey("codditt", "mc_mgauto")]
[Table("mgautoconf")]
public partial class mgautoconf
{
    /// <summary>
    /// Ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice 1.o Magaz.
    /// </summary>
    [Key]
    public short mc_mgauto { get; set; }

    /// <summary>
    /// Codice Cliente/fornitore Documento
    /// </summary>
    public int mc_conto { get; set; }

    /// <summary>
    /// Serie Documento
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string mc_serie { get; set; } = null!;

    /// <summary>
    /// Tipo bolla/fattura documento
    /// </summary>
    public short mc_tipobf { get; set; }

    /// <summary>
    /// Causale di scarico
    /// </summary>
    public short mc_causcar { get; set; }

    /// <summary>
    /// Causale di carico
    /// </summary>
    public short mc_caucar { get; set; }

    /// <summary>
    /// Causale di scarico nulla
    /// </summary>
    public short mc_causcarnull { get; set; }

    /// <summary>
    /// Causale di carico nulla
    /// </summary>
    public short mc_caucarnull { get; set; }

    /// <summary>
    /// Server database
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? mc_server { get; set; }

    /// <summary>
    /// Nome database
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? mc_database { get; set; }

    /// <summary>
    /// Utente accesso database
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? mc_utente { get; set; }

    /// <summary>
    /// Password accesso database
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? mc_password { get; set; }

    /// <summary>
    /// Autenticazione integrata
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mc_authint { get; set; } = null!;

    /// <summary>
    /// Codice iva
    /// </summary>
    public short mc_codciva { get; set; }

    /// <summary>
    /// Codice contropartita
    /// </summary>
    public short mc_codcove { get; set; }

    /// <summary>
    /// Codice Cliente/fornitore Documento Versamento
    /// </summary>
    public int mc_contovers { get; set; }

    /// <summary>
    /// Tipo bolla/fattura documento Versamento
    /// </summary>
    public short mc_tipobfvers { get; set; }

    /// <summary>
    /// Codice Cliente/fornitore Documento Prelievo
    /// </summary>
    public int mc_contoprel { get; set; }

    /// <summary>
    /// Tipo bolla/fattura documento Prelievo
    /// </summary>
    public short mc_tipobfprel { get; set; }

    /// <summary>
    /// Codice Cliente/fornitore Documento Inventario
    /// </summary>
    public int mc_contoinv { get; set; }

    /// <summary>
    /// Tipo bolla/fattura documento Inventario
    /// </summary>
    public short mc_tipobfinv { get; set; }

    /// <summary>
    /// Modello documento da generare
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string mc_modellidoc { get; set; } = null!;

    /// <summary>
    /// Modelli di versamento
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string mc_modellovers { get; set; } = null!;

    /// <summary>
    /// Modello di prelievo
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string mc_modelloprel { get; set; } = null!;

    /// <summary>
    /// Modello di inventario
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string mc_modelloinv { get; set; } = null!;
}
