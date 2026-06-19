using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Table("TTCASTBU")]
[Index("tt_codcena", Name = "TTCASTBU_pa2_codcena")]
[Index("tt_commeca", Name = "TTCASTBU_pa2_commeca")]
[Index("tt_conto", Name = "TTCASTBU_pa2_conto")]
[Index("tt_coddica", Name = "TTCASTBU_pb_coddica")]
[Index("tt_riga", Name = "TTCASTBU_pb_riga")]
public partial class TTCASTBU
{
    public int instid { get; set; }

    [Key]
    public int tt_progr { get; set; }

    /// <summary>
    /// cod gruppo aziende
    /// </summary>
    public short tt_codgrua { get; set; }

    /// <summary>
    /// Tipo Budget
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tt_tipork { get; set; } = null!;

    /// <summary>
    /// Cod. aggregazione budget (tabdica)
    /// </summary>
    [StringLength(12)]
    [Unicode(false)]
    public string tt_coddica { get; set; } = null!;

    /// <summary>
    /// tipologia di centro di costo (come in testata) a cui lo schema si apllica
    /// </summary>
    public short tt_codtcdc { get; set; }

    /// <summary>
    /// Esercizio gruppo
    /// </summary>
    public short tt_escompg { get; set; }

    /// <summary>
    /// n. revisione (0=base)
    /// </summary>
    public short tt_rev { get; set; }

    /// <summary>
    /// Riga (anche ins. tra una riga e l&apos;altra...)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_riga { get; set; }

    /// <summary>
    /// ordinamento righe in visulizzazione
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string tt_ordin { get; set; } = null!;

    /// <summary>
    /// tipo di dato visualizzato : V=valore Q=qta E=entrambi
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tt_tipodatov { get; set; } = null!;

    /// <summary>
    /// Dare/Avere (D=costo, A=ricavo)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tt_darave { get; set; } = null!;

    /// <summary>
    /// conto ca
    /// </summary>
    public int tt_conto { get; set; }

    /// <summary>
    /// Cod. centro CA (DIM)
    /// </summary>
    public short tt_codcena { get; set; }

    /// <summary>
    /// Cod. Linea/prodotto (DIM)
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string tt_codcfam { get; set; } = null!;

    /// <summary>
    /// Commessa (DIM)
    /// </summary>
    public int tt_commeca { get; set; }

    /// <summary>
    /// Sottocommessa &apos; obsoleto (deve sparire)
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string tt_subcommeca { get; set; } = null!;

    /// <summary>
    /// cod. wbs (DIM)
    /// </summary>
    public int tt_idwbs { get; set; }

    /// <summary>
    /// cod. divisione (DIM)
    /// </summary>
    public short tt_coddivi { get; set; }

    /// <summary>
    /// Codice stabilimento/fil/negozio (DIM)
    /// </summary>
    public int tt_codstab { get; set; }

    /// <summary>
    /// Cod. prodotto/articolo (DIM)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string tt_codart { get; set; } = null!;

    /// <summary>
    /// fase prodotto/articolo (DIM sub a sopra)
    /// </summary>
    public short tt_fase { get; set; }

    /// <summary>
    /// cod cliente (DIM futura)
    /// </summary>
    public int tt_codcli { get; set; }

    /// <summary>
    /// valore dimensione
    /// </summary>
    [StringLength(12)]
    [Unicode(false)]
    public string tt_coddicv { get; set; } = null!;

    /// <summary>
    /// Unità di misura
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string tt_unmis { get; set; } = null!;

    /// <summary>
    /// Quantità prevenivo
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_quantpr { get; set; }

    /// <summary>
    /// Importo preventivo
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_importopr { get; set; }

    /// <summary>
    /// Quantità consuntivo
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_quant { get; set; }

    /// <summary>
    /// Importo consuntivo
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_importo { get; set; }

    /// <summary>
    /// ditta per join con prian2
    /// </summary>
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Progressivo per join con priana2
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_progr2 { get; set; }

    /// <summary>
    /// riga all interno del progressivo (per join con priana2)
    /// </summary>
    public int tt_rigarg { get; set; }

    /// <summary>
    /// Quantità preventivo mese 1
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_qtap_1 { get; set; }

    /// <summary>
    /// Importo preventivo mese 1
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_impp_1 { get; set; }

    /// <summary>
    /// Quantità preventivo mese 2
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_qtap_2 { get; set; }

    /// <summary>
    /// Importo preventivo mese 2
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_impp_2 { get; set; }

    /// <summary>
    /// Quantità preventivo mese 3
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_qtap_3 { get; set; }

    /// <summary>
    /// Importo preventivo mese 3
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_impp_3 { get; set; }

    /// <summary>
    /// Quantità preventivo mese 4
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_qtap_4 { get; set; }

    /// <summary>
    /// Importo preventivo mese 4
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_impp_4 { get; set; }

    /// <summary>
    /// Quantità preventivo mese 5
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_qtap_5 { get; set; }

    /// <summary>
    /// Importo preventivo mese 5
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_impp_5 { get; set; }

    /// <summary>
    /// Quantità preventivo mese 6
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_qtap_6 { get; set; }

    /// <summary>
    /// Importo preventivo mese 6
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_impp_6 { get; set; }

    /// <summary>
    /// Quantità preventivo mese 7
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_qtap_7 { get; set; }

    /// <summary>
    /// Importo preventivo mese 7
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_impp_7 { get; set; }

    /// <summary>
    /// Quantità preventivo mese 8
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_qtap_8 { get; set; }

    /// <summary>
    /// Importo preventivo mese 8
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_impp_8 { get; set; }

    /// <summary>
    /// Quantità preventivo mese 9
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_qtap_9 { get; set; }

    /// <summary>
    /// Importo preventivo mese 9
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_impp_9 { get; set; }

    /// <summary>
    /// Quantità preventivo mese 10
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_qtap_10 { get; set; }

    /// <summary>
    /// Importo preventivo mese 10
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_impp_10 { get; set; }

    /// <summary>
    /// Quantità preventivo mese 11
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_qtap_11 { get; set; }

    /// <summary>
    /// Importo preventivo mese 11
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_impp_11 { get; set; }

    /// <summary>
    /// Quantità preventivo mese 12
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_qtap_12 { get; set; }

    /// <summary>
    /// Importo preventivo mese 12
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_impp_12 { get; set; }

    /// <summary>
    /// Quantità consuntivo mese 1
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_qta_1 { get; set; }

    /// <summary>
    /// Importo consuntivo mese 1
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_imp_1 { get; set; }

    /// <summary>
    /// Quantità consuntivo mese 2
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_qta_2 { get; set; }

    /// <summary>
    /// Importo consuntivo mese 2
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_imp_2 { get; set; }

    /// <summary>
    /// Quantità consuntivo mese 3
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_qta_3 { get; set; }

    /// <summary>
    /// Importo consuntivo mese 3
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_imp_3 { get; set; }

    /// <summary>
    /// Quantità consuntivo mese 4
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_qta_4 { get; set; }

    /// <summary>
    /// Importo consuntivo mese 4
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_imp_4 { get; set; }

    /// <summary>
    /// Quantità consuntivo mese 5
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_qta_5 { get; set; }

    /// <summary>
    /// Importo consuntivo mese 5
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_imp_5 { get; set; }

    /// <summary>
    /// Quantità consuntivo mese 6
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_qta_6 { get; set; }

    /// <summary>
    /// Importo consuntivo mese 6
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_imp_6 { get; set; }

    /// <summary>
    /// Quantità consuntivo mese 7
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_qta_7 { get; set; }

    /// <summary>
    /// Importo consuntivo mese 7
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_imp_7 { get; set; }

    /// <summary>
    /// Quantità consuntivo mese 8
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_qta_8 { get; set; }

    /// <summary>
    /// Importo consuntivo mese 8
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_imp_8 { get; set; }

    /// <summary>
    /// Quantità consuntivo mese 9
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_qta_9 { get; set; }

    /// <summary>
    /// Importo consuntivo mese 9
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_imp_9 { get; set; }

    /// <summary>
    /// Quantità consuntivo mese 10
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_qta_10 { get; set; }

    /// <summary>
    /// Importo consuntivo mese 10
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_imp_10 { get; set; }

    /// <summary>
    /// Quantità consuntivo mese 11
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_qta_11 { get; set; }

    /// <summary>
    /// Importo consuntivo mese 11
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_imp_11 { get; set; }

    /// <summary>
    /// Quantità consuntivo mese 12
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_qta_12 { get; set; }

    /// <summary>
    /// Importo consuntivo mese 12
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_imp_12 { get; set; }
}
