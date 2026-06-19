using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Esercizi contabili
/// </summary>
[PrimaryKey("tb_codesco", "codditt")]
[Table("tabesco")]
public partial class tabesco
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Cod. ident. esercizio contabile
    /// </summary>
    [Key]
    public short tb_codesco { get; set; }

    /// <summary>
    /// Descrizione esercizio contabile
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_desesco { get; set; }

    /// <summary>
    /// data inizio esercizio
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tb_dtineser { get; set; }

    /// <summary>
    /// data fine esercizio
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tb_dtfieser { get; set; }

    /// <summary>
    /// Data approvazione bilancio : termine statutario
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tb_dtbilsta { get; set; }

    /// <summary>
    ///                                        : data effettiva
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tb_dtbileff { get; set; }

    /// <summary>
    /// Gestione di un bilancio diverso da 12 mesi ? (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_bilstraor { get; set; } = null!;

    /// <summary>
    /// Operazione straordinaria nel periodo d&apos;imposta ? (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_flopestr { get; set; } = null!;

    /// <summary>
    /// Se operazione straordinaria : num.esercizio correlato
    /// </summary>
    public short tb_numestr { get; set; }

    /// <summary>
    /// Codice situazione società [tabsiso]
    /// </summary>
    public short tb_cdtsitso { get; set; }

    /// <summary>
    /// Tipo contabilità (O=ordinaria/S=semplificata/C=professionista ord. con cronologico)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_aztipcont { get; set; } = null!;

    /// <summary>
    /// Se prof.semplificata-Tipo gestione incassi e pagamenti:N=no/U=registro unico/S=reg.separato/I=prospetto su registri IVA  #
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_azcoprof { get; set; } = null!;

    /// <summary>
    /// Soggetto agevolato : N=no/I=nuova iniziativa produttiva/M=soggetto marginale                                     #
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_azcosoga { get; set; } = null!;

    /// <summary>
    /// Se PF : soggetto forfetario ? (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_forfflge { get; set; } = null!;

    /// <summary>
    ///            se forfetario : tabella forfait redditi  /iva         [tabdfor]
    /// </summary>
    public short tb_forfctre { get; set; }

    /// <summary>
    /// Primo esercizio di quella ditta 0=no 1=si
    /// </summary>
    public short tb_forfctiv { get; set; }

    /// <summary>
    /// SE PG : ente non commerciale con forfait redditi (disciplina ex art.109 bis) ? (S/N)                                             #
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_azconcfo { get; set; } = null!;

    /// <summary>
    /// Stampa situaz.E/P : 1° % ricarica rimanenze finali
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_perricr1 { get; set; }

    /// <summary>
    ///                            : 2° % ricarica rimanenze finali
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_perricr2 { get; set; }

    /// <summary>
    /// Cod. ident. esercizio a livello di gruppo aziende
    /// </summary>
    public short tb_codescg { get; set; }

    /// <summary>
    /// cod. gruppo azienda (per join con tabescg) (come in  azcodgrua di tabanaz)
    /// </summary>
    public short tb_codgrua { get; set; }

    /// <summary>
    /// è gestita in questo eserizio la Contab analitica Duplice contabile ? (S/N)                                             #
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_gestcadp { get; set; } = null!;

    [ForeignKey("codditt")]
    [InverseProperty("tabescos")]
    public virtual anaditac coddittNavigation { get; set; } = null!;
}
