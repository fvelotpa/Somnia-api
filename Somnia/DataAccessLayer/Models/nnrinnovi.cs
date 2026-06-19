using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Canoni/rinnovi contratti ass.
/// </summary>
[PrimaryKey("nnr_numcontr", "nnr_rinnid", "codditt")]
[Table("nnrinnovi")]
public partial class nnrinnovi
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// numero contratto
    /// </summary>
    [Key]
    public int nnr_numcontr { get; set; }

    /// <summary>
    /// id rinnovo
    /// </summary>
    [Key]
    public int nnr_rinnid { get; set; }

    /// <summary>
    /// note varie (es. : cosa è compreso e cosa non)
    /// </summary>
    [Unicode(false)]
    public string? nnr_note { get; set; }

    /// <summary>
    /// Stato periodo C=in corso, Z=chiuso
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string nnr_statusp { get; set; } = null!;

    /// <summary>
    /// fatturato il canone  per il periodo in corso
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string nnr_fatturato { get; set; } = null!;

    /// <summary>
    /// Tipo determinaz. canoni : S/A (S=sintetico, sulla testata, A=sulle righe , M = analitico con fatt.sint)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string nnr_tpdetcan { get; set; } = null!;

    /// <summary>
    /// anno del periodo corrente
    /// </summary>
    public short nnr_annocorr { get; set; }

    /// <summary>
    /// periodo del periodo corrente (es. 2 = secondo trimestre, se durata contratto trimetsrale; se anno sempre 1)
    /// </summary>
    public short nnr_percorr { get; set; }

    /// <summary>
    /// Periodo fatt. canone (rateizzaz. fattura). :  mese, bimestre, trimestre, quadrim(R) , semestre (U), anno, unica soluzione (X)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string nnr_periodfc { get; set; } = null!;

    /// <summary>
    /// data decorrenza attuale del canone (datini)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? nnr_datadec { get; set; }

    /// <summary>
    /// data scadenza ( attuale del canone) (datfin)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? nnr_datascad { get; set; }

    /// <summary>
    /// canone  del periodo  in corso (è il rateo se applica il rateo ed è il primo per.)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal nnr_canoneac { get; set; }

    /// <summary>
    /// importo canone in corso relativo all&apos;anno (o al periodo del canone, se diverso dall&apos;anno)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal nnr_canonean { get; set; }

    /// <summary>
    /// Descriz. in fattura canone
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? nnr_descanf { get; set; }

    /// <summary>
    /// cod. pagamento canone (in base alla fatturazione)
    /// </summary>
    public short nnr_codpaga { get; set; }

    /// <summary>
    /// cod. agente
    /// </summary>
    public short nnr_codcage { get; set; }

    /// <summary>
    /// cod. agente 2
    /// </summary>
    public short nnr_codcage2 { get; set; }

    /// <summary>
    /// Perc. provvigioni
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal nnr_provv { get; set; }

    /// <summary>
    /// Perc. 2.a provvigione
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal nnr_provv2 { get; set; }

    /// <summary>
    /// Importo Provv. 1.o agente
    /// </summary>
    [Column(TypeName = "money")]
    public decimal nnr_vprovv { get; set; }

    /// <summary>
    /// Importo provv. 2.o agente
    /// </summary>
    [Column(TypeName = "money")]
    public decimal nnr_vprovv2 { get; set; }

    /// <summary>
    /// percorso file doc/pdf associato
    /// </summary>
    [StringLength(255)]
    public string? nnr_pathfile { get; set; }

    /// <summary>
    /// data ultima operazione di modifica/inserimento (agg in automatico al salvataggio)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime nnr_ultagg { get; set; }

    /// <summary>
    /// nome operatore ultimo
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string nnr_opnome { get; set; } = null!;

    /// <summary>
    /// data fatturato fino al ...
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? nnr_dtfcultf { get; set; }

    /// <summary>
    /// canone  del periodo  in corso giàfatturato
    /// </summary>
    [Column(TypeName = "money")]
    public decimal nnr_canonefat { get; set; }

    /// <summary>
    /// Rinnovo con prezzi definitivi
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string nnr_definitivo { get; set; } = null!;

    /// <summary>
    /// cod. agente 3
    /// </summary>
    public short nnr_codcage3 { get; set; }

    /// <summary>
    /// cod. agente 4
    /// </summary>
    public short nnr_codcage4 { get; set; }

    /// <summary>
    /// cod. agente 5
    /// </summary>
    public short nnr_codcage5 { get; set; }

    /// <summary>
    /// Perc. 3.a provvigione
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal nnr_provv3 { get; set; }

    /// <summary>
    /// Perc. 4.a provvigione
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal nnr_provv4 { get; set; }

    /// <summary>
    /// Perc. 5.a provvigione
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal nnr_provv5 { get; set; }

    /// <summary>
    /// Importo provv. 3.o agente
    /// </summary>
    [Column(TypeName = "money")]
    public decimal nnr_vprovv3 { get; set; }

    /// <summary>
    /// Importo provv. 4.o agente
    /// </summary>
    [Column(TypeName = "money")]
    public decimal nnr_vprovv4 { get; set; }

    /// <summary>
    /// Importo provv. 5.o agente
    /// </summary>
    [Column(TypeName = "money")]
    public decimal nnr_vprovv5 { get; set; }

    /// <summary>
    /// Importo primo periodo con fatturazione mese per mese
    /// </summary>
    [Column(TypeName = "money")]
    public decimal nnr_importo1 { get; set; }

    /// <summary>
    /// Importo periodo 2 con fatturazione mese per mese
    /// </summary>
    [Column(TypeName = "money")]
    public decimal nnr_importo2 { get; set; }

    /// <summary>
    /// Importo periodo 3 con fatturazione mese per mese
    /// </summary>
    [Column(TypeName = "money")]
    public decimal nnr_importo3 { get; set; }

    /// <summary>
    /// Importo periodo 4 con fatturazione mese per mese
    /// </summary>
    [Column(TypeName = "money")]
    public decimal nnr_importo4 { get; set; }

    /// <summary>
    /// Importo periodo 5 con fatturazione mese per mese
    /// </summary>
    [Column(TypeName = "money")]
    public decimal nnr_importo5 { get; set; }

    /// <summary>
    /// Importo periodo 6 con fatturazione mese per mese
    /// </summary>
    [Column(TypeName = "money")]
    public decimal nnr_importo6 { get; set; }

    /// <summary>
    /// Importo periodo 7 con fatturazione mese per mese
    /// </summary>
    [Column(TypeName = "money")]
    public decimal nnr_importo7 { get; set; }

    /// <summary>
    /// Importo periodo 8 con fatturazione mese per mese
    /// </summary>
    [Column(TypeName = "money")]
    public decimal nnr_importo8 { get; set; }

    /// <summary>
    /// Importo periodo 9 con fatturazione mese per mese
    /// </summary>
    [Column(TypeName = "money")]
    public decimal nnr_importo9 { get; set; }

    /// <summary>
    /// Importo periodo 10 con fatturazione mese per mese
    /// </summary>
    [Column(TypeName = "money")]
    public decimal nnr_importo10 { get; set; }

    /// <summary>
    /// Importo periodo 11 con fatturazione mese per mese
    /// </summary>
    [Column(TypeName = "money")]
    public decimal nnr_importo11 { get; set; }

    /// <summary>
    /// Importo periodo 12 con fatturazione mese per mese
    /// </summary>
    [Column(TypeName = "money")]
    public decimal nnr_importo12 { get; set; }

    /// <summary>
    /// Descrizione primo periodo per fatturazione mese per mese
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? nnr_descriz1 { get; set; }

    /// <summary>
    /// Descrizione periodo 2 per fatturazione mese per mese
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? nnr_descriz2 { get; set; }

    /// <summary>
    /// Descrizione periodo 3 per fatturazione mese per mese
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? nnr_descriz3 { get; set; }

    /// <summary>
    /// Descrizione periodo 4 per fatturazione mese per mese
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? nnr_descriz4 { get; set; }

    /// <summary>
    /// Descrizione periodo 5 per fatturazione mese per mese
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? nnr_descriz5 { get; set; }

    /// <summary>
    /// Descrizione periodo 6 per fatturazione mese per mese
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? nnr_descriz6 { get; set; }

    /// <summary>
    /// Descrizione periodo 7 per fatturazione mese per mese
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? nnr_descriz7 { get; set; }

    /// <summary>
    /// Descrizione periodo 8 per fatturazione mese per mese
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? nnr_descriz8 { get; set; }

    /// <summary>
    /// Descrizione periodo 9 per fatturazione mese per mese
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? nnr_descriz9 { get; set; }

    /// <summary>
    /// Descrizione periodo 10 per fatturazione mese per mese
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? nnr_descriz10 { get; set; }

    /// <summary>
    /// Descrizione periodo 11 per fatturazione mese per mese
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? nnr_descriz11 { get; set; }

    /// <summary>
    /// Descrizione periodo 12 per fatturazione mese per mese
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? nnr_descriz12 { get; set; }
}
