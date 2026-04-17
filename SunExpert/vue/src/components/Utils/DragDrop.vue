<template>
	<div class="vue-drag-n-drop">
		<v-col cols="12">
			<h2>
				{{ originalTitle }}
			</h2>
			<div class="dd-first-group" v-if="hidden">
				<Container
					@drop="onDrop"
					group-name="col"
					:orientation="'horizontal'"
					:get-child-payload="getOriginalCardPayload()"
					drag-class="dd-card-ghost"
					drop-class="dd-card-ghost-drop"
				>
					<Draggable v-for="(item, iind) in items" :key="iind">
						<slot name="dd-card" v-bind:cardData="item">
							<div class="card">
								<p>
									{{ item }}
								</p>
							</div>
						</slot>
					</Draggable>
				</Container>
			</div>
			<hr />
			<h2 style="margin-top: 20px">
				{{ dropzonesTitle }}
			</h2>
			<div class="dd-drop-actions" v-if="enableSave || enableCancel">
				<v-btn color="info" v-if="enableSave" @click="saveClicked()">
					Guardar
				</v-btn>
				<button
					class="button dd-cancel"
					v-if="enableCancel"
					@click="cancelClicked()"
				>
					Cancel
				</button>
				
				<v-btn color="success" v-if="enableTransfer" @click="trasnferClicked()">
					Tranferencia
					<v-icon right>mdi-transfer</v-icon>
				</v-btn>
				<v-btn
					color="warning"	
					v-if="enableTempPuple"
					@click="tempPupleClicked()"
				>
					Temp. Pulpa
				</v-btn>
			</div>
			<v-col cols="12" xl="12" lg="12" md="12" sm="12" xs="12">
				<v-row style="margin-top: 10px; margin: 0px 300px" justify="center">
					<v-col
						align="center"
						cols="12"
						xl="4"
						lg="4"
						md="4"
						v-for="(item, ind) in dropGroups"
						v-bind:key="ind"
						class="dd-drop-container"
					>
						<b>{{ item.name }}</b>
						<Container
							group-name="col"
							@drop="(e) => onCardDrop(item.name, e, item)"
							:get-child-payload="getCardPayload(item.name)"
							drag-class="dd-card-ghost"
							drop-class="dd-card-ghost-drop"
						>
							<Draggable
								v-for="(card, cid) in item.children"
								:key="cid"
							>
								<slot name="dd-card" v-bind:cardData="card">
									<div class="card">
										<p>
											{{ card }}
										</p>
									</div>
								</slot>
							</Draggable>
						</Container>
					</v-col>
				</v-row>
			</v-col>

			<!-- <div class="dd-drop-actions" v-if="enableSave || enableCancel">
				<v-btn color="info" v-if="enableSave" @click="saveClicked()">
					Guardar
				</v-btn>
				<button
					class="button dd-cancel"
					v-if="enableCancel"
					@click="cancelClicked()"
				>
					Cancel
				</button>
			</div> -->
		</v-col>
	</div>
</template>

<script>
	import { Container, Draggable } from "vue-smooth-dnd";
	import _ from "lodash";
	//import RequiredProps from "./drag-n-drop-props.js";

	export default {
		name: "DragDrop",
		components: { Container, Draggable },
		props: {
			inPlace: { type: Boolean, default: false },
			dropzones: null,
			originalData: null,
			originalTitle: {
				type: String,
				required: false,
				default: "",
			},
			dropzonesTitle: {
				type: String,
				required: false,
				default: "Distribution data",
			},
			enableSave: {
				type: Boolean,
				required: false,
				default: false,
			},
			enableCancel: {
				type: Boolean,
				required: false,
				default: false,
			},
			enableTempPuple: {
				type: Boolean,
				required: false,
				default: false,
			},
			hidden: {type: Boolean, default: true},
			enableTransfer:{
				type: Boolean,
				required: false,
				default: false,
			},
			itemsReceived: null
			
		}, //RequiredProps,

		data() {
			return {
				items: [],
				dropGroups: [],
			};
		},

		watch: {
			itemsReceived(newValue, oldValue) {
				this.items = this.itemsReceived; 
			}
		},
		

		created() {
				

			if (this.inPlace) {
				this.items = this.originalData;
				this.dropGroups = this.dropzones;
				
			} else {
				
				this.items = _.cloneDeep(this.originalData);
				this.dropGroups = _.cloneDeep(this.dropzones);
			}
		},

		methods: {
			/**
			 * Even that runs when an item is dropped in the original list bucket.
			 * @param {Object} dropResult Holds the value of what is dropped.
			 * @public
			 */
			onDrop(dropResult) {
				this.items = this.applyDrag(this.items, dropResult);
				this.$emit("dropInOriginalBucket", dropResult, this.dropGroups );
			},

			/**
			 * Runs when the card is dropped in any of the drop buckets. Handles the dropping into new bucket and
			 * removing from original bucket.
			 * @param {String} columnId Holds the ID of the original bucket tot get the card.
			 * @param {Object} dropResult Holds the drop result.
			 */
			onCardDrop(columnId, dropResult, itemGroup) {
				if (
					dropResult.removedIndex !== null ||
					dropResult.addedIndex !== null
				) {
					if (dropResult.removedIndex !== null) {
						let found = this.dropGroups.filter(
							(p) => p.name === columnId
						)[0];
						found.children.splice(dropResult.removedIndex, 1);
					}

					if (dropResult.addedIndex !== null) {
						let found = this.dropGroups.filter(
							(p) => p.name === columnId
						)[0];
						found.children.splice(
							dropResult.addedIndex,
							0,
							dropResult.payload
						);
					}
				}

				this.$emit("dropInDestinationBucket", columnId, dropResult, itemGroup);
			},

			/**
			 * Gets the card payload
			 * @param {String} Holds the ID.
			 */
			getCardPayload(id) {
				let that = this;
				return function (index) {
					let found = that.dropGroups.filter((p) => p.name === id)[0]
						.children[index];

					return found;
				};
			},

			/**
			 * Same as card payload but this is only implemented in original list.
			 * @public
			 */
			getOriginalCardPayload() {
				let that = this;
				return function (index) {
					return that.items[index];
				};
			},

			/**
			 * Applies the dragging result. It removes the item from original bucket and keeps it in new new list.
			 * @param {Array} arr Holds the array.
			 * @param {Object} dragResult Holds the drag information.
			 * @returns the new corrected list.
			 * @public
			 */
			applyDrag(arr, dragResult) {
				const { removedIndex, addedIndex, payload } = dragResult;
				if (removedIndex === null && addedIndex === null) return arr;

				const result = [...arr];
				let itemToAdd = payload;

				if (removedIndex !== null) {
					itemToAdd = result.splice(removedIndex, 1)[0];
				}

				if (addedIndex !== null) {
					result.splice(addedIndex, 0, itemToAdd);
				}

				return result;
			},

			/**
			 * Runs when save button is clicked. It first validates if all the items from the original list is empty.
			 * @public
			 */
			saveClicked() {
				/**
				 * @event save Emits when save is clicked so that the parent component can appropriately handle it.
				 * @type {Object}
				 */
				this.$emit("save", {
					dropzones: this.dropGroups,
					originalBucket: this.items,
				});
			},

			cancelClicked() {
				/**
				 * @event cancel Handles the cancellation.
				 */
				this.$emit("cancel");
			},

			trasnferClicked() {
				/**
				 * @event  Handles the transferencia.
				 */
				this.$emit("transfer");
			},

			tempPupleClicked() {
				/**
				 * @event  Handles the temperature pulpe.
				 */
				this.$emit("tempPuple");
			},
		},
	};
</script>

<style>
	.dd-drop-container {
		border-radius: 5px;
		vertical-align: top;
		width: 200px;
		align-self: flex-start !important;
		
		padding: 10px;
		margin: 5px;
		min-height: 5em;
		margin-right: 10px;
		white-space: normal;
		background-color: #f3f3f3;
		box-shadow: 0 1px 1px rgba(0, 0, 0, 0.12), 0 1px 1px rgba(0, 0, 0, 0.24);
	}

	.card {
		margin: 5px;
		width: 200px;
		background-color: white;
		box-shadow: 0 1px 1px rgba(0, 0, 0, 0.12), 0 1px 1px rgba(0, 0, 0, 0.24);
		padding: 10px;
	}

	.dd-result-group {
		overflow: auto;
		white-space: nowrap;
	}

	.dd-first-group {
		overflow-y: auto;
		max-height: 200px;
	}

	.dd-first-group > .smooth-dnd-container {
		min-height: 100px;
		white-space: unset;
	}

	.dd-drop-container .smooth-dnd-container {
		min-height: 30px !important;
	}

	.dd-drop-actions {
		text-align: center;
		margin: 10px 0px;
	}

	.dd-drop-actions button {
		margin-right: 10px;
		padding: 10px;
		background-color: white;
		border-radius: 5px;
	}

	/* .dd-save {
			background: #5cdb95 !important;
			border: none;
			cursor: pointer;
		} */

	.dd-cancel {
		border: none;
		cursor: pointer;
	}
</style>
