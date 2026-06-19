using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Movimenti di cassa
/// </summary>
[PrimaryKey("codditt", "mc_progr")]
[Table("movcassa")]
[Index("mc_progr", Name = "movcassa_mc_progr")]
public partial class movcassa
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// identificativo record
    /// </summary>
    [Key]
    public int mc_progr { get; set; }

    /// <summary>
    /// Associazione con il recordo di chiusura in RECHIUSC
    /// </summary>
    public int mc_idchiusura { get; set; }

    /// <summary>
    /// Data apertura di cassa associata
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime mc_datapertura { get; set; }

    /// <summary>
    /// Causale moviment: &apos;F&apos; = Prelievo fondo dalla cassa; &apos;V&apos; = Versametno fondo nella cassa  &apos;P&apos; = Prelievo (altri pagamenti); &apos;A&apos; = Aggiunta (altri incassi); &apos;I&apos; = Incasso credito precedente
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mc_causale { get; set; } = null!;

    /// <summary>
    /// Codice Pagamento
    /// </summary>
    public short mc_codpaga { get; set; }

    /// <summary>
    /// Tipo incasso ecr (&apos; &apos; = Nessuno, C=contanti, &apos;A&apos;=assegni V=carte di credito B=bancomat F=finanz. Z=altro &apos;P&apos;=Buono Pasto)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mc_tipincecr { get; set; } = null!;

    /// <summary>
    /// Codice conto
    /// </summary>
    public int mc_conto { get; set; }

    /// <summary>
    /// Anno partita (chiave scaden)
    /// </summary>
    public short mc_annpar { get; set; }

    /// <summary>
    /// Serie partita  (chiave scaden)
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string mc_alfpar { get; set; } = null!;

    /// <summary>
    /// Numero partita  (chiave scaden)
    /// </summary>
    public int mc_numpar { get; set; }

    /// <summary>
    /// Numero rata  (chiave scaden)
    /// </summary>
    public short mc_numrata { get; set; }

    /// <summary>
    /// Reg. di pn integrativa (chiave scaden)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mc_integr { get; set; } = null!;

    /// <summary>
    /// Data registrazione (chiave prinot)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime mc_datreg { get; set; }

    /// <summary>
    /// Numero registrazione  (chiave prinot)
    /// </summary>
    public int mc_numreg { get; set; }

    /// <summary>
    /// Riga registrazione  (chiave prinot)
    /// </summary>
    public int mc_riga { get; set; }

    /// <summary>
    /// Dare\Avere
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mc_darave { get; set; } = null!;

    /// <summary>
    /// Importo
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mc_importo { get; set; }

    /// <summary>
    /// Codice Valuta
    /// </summary>
    public short mc_valuta { get; set; }

    /// <summary>
    /// Cambio per operazioni in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mc_cambio { get; set; }

    /// <summary>
    /// Note
    /// </summary>
    [Unicode(false)]
    public string? mc_note { get; set; }

    /// <summary>
    /// Nome operatore
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string mc_opnome { get; set; } = null!;

    /// <summary>
    /// Nome PC / Sessione terminal (per individuare l&apos;associazione fra PC e registratore di cassa da utilizzare)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string mc_codrepc { get; set; } = null!;

    /// <summary>
    /// Data operazione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime mc_datmov { get; set; }

    /// <summary>
    /// Ora inizio validità
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mc_oramovi { get; set; }

    /// <summary>
    /// Se incasso credito precedente, indica un abbuono sul valore della scadenza\partita
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mc_abbuono { get; set; } = null!;

    /// <summary>
    /// identificativo record collegato (per movimenti di rettifica incassi) 
    /// </summary>
    public int mc_progrcoll { get; set; }

    /// <summary>
    /// Codice Tessera Interno
    /// </summary>
    public int mc_codtes { get; set; }

    /// <summary>
    /// Codice promozione
    /// </summary>
    public int mc_codreto { get; set; }
}
